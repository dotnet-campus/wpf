using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

public sealed partial class MediaFoundationResourceTests
{
    private const int PrerollCallbackFailure = unchecked((int)0x80004005);

    /// <summary>Samples the real preroll callback and checks that a later same-source transition does not repeat it.</summary>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task WhenPrerollIsDeliveredThenSameSourceSeekDoesNotResubmitItAsync(bool failCallback)
    {
        TimeSpan timeout = TimeSpan.FromSeconds(10);
        string path = Path.Combine(AppContext.BaseDirectory, "Results", "preroll-" + Guid.NewGuid().ToString("N") + ".avi");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        WriteSourceReaderAvi(path, false);
        var media = IndependentMediaIdentity.Create();
        var trace = new PrerollTrace(media.Pointer, failCallback);
        try
        {
            AttachPrerollTrace(media, trace);
            Assert.AreEqual(0, IdentityOpen(media.Pointer, path));
            await media.Completion.WaitAsync(timeout);
            PrerollMetadata metadata = await trace.FirstPreroll.Task.WaitAsync(timeout);
            var owner = media.Owner;
            Assert.IsNotNull(owner);

            // The descriptor returns before the proxy records the dispatch result; fence the FIFO.
            await FencePrerollEventsAsync(timeout);
            var events = (MediaEventProxy?)typeof(IndependentMediaIdentity)
                .GetField("_events", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(media);
            Assert.IsNotNull(events);
            int dispatchResult = events.LastDispatchResult;
            Assert.AreEqual(failCallback ? PrerollCallbackFailure : 0, dispatchResult);
            Assert.AreEqual((IndependentMediaState.Opened, 0), (media.State, media.Failure));
            var expected = new PrerollMetadata(0, 1, 0, 0, 0, 1, 0, 40000000, 0, 2, 0, 1);
            Assert.AreEqual((expected, expected), (await trace.FirstOpened.Task.WaitAsync(timeout), metadata));

            long epoch = owner.Epoch;
            Assert.AreEqual(0, IdentityScrub(media.Pointer, 1));
            Assert.AreEqual(0, IdentityUiRequest(media.Pointer));
            Assert.AreEqual(0, IdentitySeek(media.Pointer, 25000000));
            await media.Completion.WaitAsync(timeout);
            await trace.NewFrame.Task.WaitAsync(timeout);
            await FencePrerollEventsAsync(timeout);
            Assert.AreSame(owner, media.Owner);
            Assert.AreEqual((epoch + 1, 25000000L, IndependentMediaState.Paused, 0),
                (owner.Epoch, owner.LastTimestamp, media.State, media.Failure));

            var packets = trace.Packets.ToArray();
            Console.WriteLine(JsonSerializer.Serialize(new { failCallback, dispatchResult, metadata, packets }));
            CollectionAssert.AreEqual(new[] { "01000000", "0B000000", "0D000000" }.Select(header => header.PadRight(40, '0')).ToArray(),
                packets.Select(packet => packet.Hex).ToArray());
        }
        finally
        {
            try
            {
                IdentityCall(media.Pointer, 5);
                await media.Completion.WaitAsync(timeout);
            }
            finally { IdentityRef(media.Pointer, 2); }
        }
    }

    private sealed record PrerollMetadata(int CanPauseHr, byte CanPause, int HasAudioHr, byte HasAudio,
        int HasVideoHr, byte HasVideo, int LengthHr, long Length, int WidthHr, uint Width, int HeightHr, uint Height);

    private sealed class PrerollTrace(nint media, bool failCallback)
    {
        internal readonly TaskCompletionSource<PrerollMetadata> FirstOpened = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource<PrerollMetadata> FirstPreroll = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource NewFrame = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly ConcurrentQueue<PrerollPacket> Packets = new();

        internal int Receive(ReadOnlySpan<byte> packet)
        {
            uint kind = BinaryPrimitives.ReadUInt32LittleEndian(packet);
            Packets.Enqueue(new PrerollPacket(kind, Convert.ToHexString(packet)));
            if (kind == 1) FirstOpened.TrySetResult(ReadPrerollMetadata(media));
            if (kind == 13) NewFrame.TrySetResult();
            if (kind == 11 && FirstPreroll.TrySetResult(ReadPrerollMetadata(media)) && failCallback)
                return PrerollCallbackFailure;
            return 0;
        }
    }

    private sealed record PrerollPacket(uint Kind, string Hex);

    private static unsafe PrerollMetadata ReadPrerollMetadata(nint media)
    {
        var (lengthHr, length, pauseHr, canPause) = IdentityDuration(media);
        nint* table = *(nint**)media;
        byte audio = byte.MaxValue, video = byte.MaxValue;
        uint width = uint.MaxValue, height = uint.MaxValue;
        int audioHr = ((delegate* unmanaged[Stdcall]<nint, byte*, int>)table[17])(media, &audio);
        int videoHr = ((delegate* unmanaged[Stdcall]<nint, byte*, int>)table[16])(media, &video);
        int widthHr = ((delegate* unmanaged[Stdcall]<nint, uint*, int>)table[19])(media, &width);
        int heightHr = ((delegate* unmanaged[Stdcall]<nint, uint*, int>)table[18])(media, &height);
        return new PrerollMetadata(pauseHr, canPause, audioHr, audio, videoHr, video, lengthHr, length, widthHr, width, heightHr, height);
    }

    private static unsafe void AttachPrerollTrace(IndependentMediaIdentity media, PrerollTrace trace)
    {
        GCHandle root = GCHandle.Alloc(trace);
        EventProxyDescriptor descriptor = new()
        {
            Handle = (nuint)GCHandle.ToIntPtr(root), Dispose = &DisposePrerollTrace, RaiseEvent = &ReceivePrerollPacket
        };
        int hr = EventProxy.Create(descriptor, out EventProxy? proxy);
        if (hr < 0) root.Free();
        Assert.AreEqual(0, hr);
        Assert.IsNotNull(proxy);
        try { Assert.AreEqual(0, media.AttachEvents(proxy)); }
        finally { proxy.Release(); }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe void DisposePrerollTrace(EventProxyDescriptor* descriptor)
        => GCHandle.FromIntPtr((nint)descriptor->Handle).Free();

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe int ReceivePrerollPacket(EventProxyDescriptor* descriptor, byte* packet, uint size)
    {
        var trace = (PrerollTrace)GCHandle.FromIntPtr((nint)descriptor->Handle).Target!;
        try { return trace.Receive(new ReadOnlySpan<byte>(packet, checked((int)size))); }
        catch (Exception error)
        {
            trace.FirstOpened.TrySetException(error);
            trace.FirstPreroll.TrySetException(error);
            trace.NewFrame.TrySetException(error);
            return error.HResult;
        }
    }

    private static async Task FencePrerollEventsAsync(TimeSpan timeout)
    {
        Assert.AreEqual(0, StateThread.Acquire(out StateThread? thread));
        Assert.IsNotNull(thread);
        try
        {
            var fence = new PrerollQueueFence();
            Assert.AreEqual(0, thread.AddItem(fence));
            await fence.Completed.Task.WaitAsync(timeout);
        }
        finally { thread.Release(); }
    }

    private sealed class PrerollQueueFence : IAvEventWorkItem
    {
        internal readonly TaskCompletionSource Completed = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public void Run() => Completed.TrySetResult();
        public void Dispose() { }
    }
}
