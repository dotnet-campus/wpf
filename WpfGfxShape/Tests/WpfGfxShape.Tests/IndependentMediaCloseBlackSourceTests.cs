using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WpfGfxShape.Core;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed unsafe class IndependentMediaCloseBlackSourceTests
{
    [TestMethod]
    public void WhenCloseKeepsTheBindingThenTheBlackSourceIsReusedAndTheLeaseOutlivesShutdown()
    {
        if (!OperatingSystem.IsWindows()) Assert.Inconclusive("Requires Windows media playback owner.");
        IndependentMediaIdentity media = IndependentMediaIdentity.Create();
        int schedules = 0;
        bool reentered = false;
        var resource = new GeneratedMediaPlayerResource(new VideoComposition(() =>
        {
            schedules++;
            reentered = Call(media, 5) == 0;
        }));
        try
        {
            InstallOwner(media, 17, 9);
            Bind(media, resource, direct: true);
            Assert.AreEqual(0, Call(media, 5));
            using var first = Acquire(resource);
            using var next = Acquire(resource);
            bool firstReady = TakeReady(resource);
            Assert.AreEqual(0, Call(media, 5));
            using var afterRepeat = Acquire(resource);
            bool secondReady = TakeReady(resource);
            Assert.AreEqual(0, Call(media, 22));
            int terminal = resource.AcquireSystemFrame(out var terminalSample);
            using var unexpected = terminalSample;
            Assert.AreEqual((true, 1, true, false, first.Source, first.Source, (17u, 9u, MilPixelFormat.Bgr32Bpp, 0u)),
                (reentered, schedules, firstReady, secondReady, next.Source, afterRepeat.Source, Read(first)));
            Assert.AreEqual((unchecked((int)0x80000013), false), (terminal, terminalSample is not null));
        }
        finally
        {
            resource.Release();
            Direct3D9Factory.Release(media.Pointer);
        }
    }

    [TestMethod]
    public void WhenInitialBindingAcquiresTwiceThenBothLeasesRetainTheSame320By200Source()
    {
        IndependentMediaIdentity media = IndependentMediaIdentity.Create();
        int passes = 0;
        var resource = new GeneratedMediaPlayerResource(new VideoComposition(() => passes++));
        SystemVideoSample? first = null;
        try
        {
            uint remainingMediaReferences;
            try
            {
                Bind(media, resource, direct: true);
                int bindingChanges = resource.ChangeCount;
                first = Acquire(resource);
                using (var second = Acquire(resource))
                {
                    Assert.AreEqual(first.Source, second.Source);
                    Assert.AreEqual(3u, ProbeSourceReferences(first.Source));
                }
                Assert.AreEqual(2u, ProbeSourceReferences(first.Source));
                Assert.AreEqual((false, 0, bindingChanges, 0L),
                    (TakeReady(resource), passes, resource.ChangeCount, media.UiFrameGeneration));
                Assert.AreEqual(0, Call(media, 22));
                Assert.AreEqual(2u, ProbeSourceReferences(first.Source));
            }
            finally
            {
                resource.Release();
                nint self = media.Pointer;
                remainingMediaReferences = ((delegate* unmanaged[Stdcall]<nint, uint>)(*(nint**)self)[2])(self);
            }
            Assert.AreEqual(0u, remainingMediaReferences);
            Assert.AreEqual(1u, ProbeSourceReferences(first.Source));
            Assert.AreEqual((320u, 200u, MilPixelFormat.Bgr32Bpp, 0u), Read(first));
        }
        finally
        {
            first?.Dispose();
        }
    }

    private static uint ProbeSourceReferences(nint source)
    {
        Direct3D9Factory.AddRef(source);
        return ((delegate* unmanaged[Stdcall]<nint, uint>)(*(nint**)source)[2])(source);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenDummySourceIsCompositedThenOnlyTheVideoRectangleBecomesOpaqueBlack(bool closeVideo)
    {
        if (!OperatingSystem.IsWindows()) Assert.Inconclusive("Requires Windows software rendering.");
        IndependentMediaIdentity media = IndependentMediaIdentity.Create();
        var resource = new GeneratedMediaPlayerResource(new VideoComposition(() => { }));
        nint target = 0, bitmap = 0;
        try
        {
            if (closeVideo) InstallOwner(media, 2, 1);
            Bind(media, resource, direct: true);
            if (closeVideo) Assert.AreEqual(0, Call(media, 5));
            Assert.AreEqual(0, Abi.BitmapRenderTargetExports.CreateDrawingIntermediate(3, 1, out target, out bitmap, false));
            uint* green = stackalloc uint[3] { 0xff00ff00, 0xff00ff00, 0xff00ff00 };
            nint bitmapLock = 0;
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, nint, uint, nint*, int>)(*(nint**)bitmap)[8])(bitmap, 0, 2, &bitmapLock));
            try
            {
                uint size;
                byte* pixels;
                Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, uint*, byte**, int>)(*(nint**)bitmapLock)[5])(bitmapLock, &size, &pixels));
                new ReadOnlySpan<uint>(green, 3).CopyTo(new Span<uint>(pixels, 3));
            }
            finally { Direct3D9Factory.Release(bitmapLock); }

            using var sample = Acquire(resource);
            Assert.AreEqual(0, SoftwareImageRenderSession.Open(target, 3, 1, out var session));
            Assert.IsNotNull(session);
            using (session)
                Assert.AreEqual(0, session.Draw(sample.Source, new(1, 0, 1, 1), true,
                    new(GeneratedImageTransform.Identity, null, 0, MilCompositingMode.SourceOver)));

            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, nint, uint, uint, byte*, int>)(*(nint**)bitmap)[7])(bitmap, 0, 12, 12, (byte*)green));
            Assert.AreEqual((0xff00ff00u, 0xff000000u, 0xff00ff00u), (green[0], green[1], green[2]));
        }
        finally
        {
            Direct3D9Factory.Release(bitmap);
            Direct3D9Factory.Release(target);
            resource.Release();
            Direct3D9Factory.Release(media.Pointer);
        }
    }

    [TestMethod]
    [DataRow(false, false, 0, true)]
    [DataRow(true, false, 1, false)]
    [DataRow(true, true, 1, true)]
    public void WhenCloseRefreshReturnsFailureThenPreviousBlackSourceAndReadySurvive(bool direct, bool requestUi, int expectedPasses, bool expectedUi)
    {
        if (!OperatingSystem.IsWindows()) Assert.Inconclusive("Requires Windows media event thread.");
        IndependentMediaIdentity media = IndependentMediaIdentity.Create();
        int passes = 0;
        var resource = new GeneratedMediaPlayerResource(new VideoComposition(() => passes++));
        var packets = new List<(uint, int)>();
        var root = GCHandle.Alloc(packets);
        EventProxy? proxy = null;
        MediaEventProxy? events = null;
        try
        {
            var descriptor = new EventProxyDescriptor { Handle = (nuint)GCHandle.ToIntPtr(root), Dispose = &DisposeClient, RaiseEvent = &Receive };
            Assert.AreEqual(0, EventProxy.Create(descriptor, out proxy));
            Assert.IsNotNull(proxy);
            Assert.AreEqual(0, MediaEventProxy.Create(proxy, out events));
            Assert.IsNotNull(events);
            InstallOwner(media, 17, 9);
            Bind(media, resource, direct);
            Assert.AreEqual(0, Call(media, 5));
            using var previous = Acquire(resource);
            Assert.IsTrue(TakeReady(resource));
            passes = 0;
            if (requestUi) Assert.AreEqual(0, Call(media, 21));

            SettleFailedRefresh(media, events);
            using var sample = Acquire(resource);
            bool first = TakeReady(resource), second = TakeReady(resource);
            events.Dispose();
            events.Completion.WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();

            Assert.AreEqual((previous.Source, (17u, 9u, MilPixelFormat.Bgr32Bpp, 0u)), (sample.Source, Read(sample)));
            Assert.AreEqual((true, false, expectedPasses, requestUi ? 1L : 0L, 0L),
                (first, second, passes, media.UiConsumedGeneration, media.UiFrameGeneration));
            (uint, int) failure = (8, unchecked((int)0x8007000E));
            CollectionAssert.AreEqual(expectedUi ? new[] { failure, (13u, 0) } : new[] { failure }, packets.ToArray());
        }
        finally
        {
            resource.Release();
            Direct3D9Factory.Release(media.Pointer);
            try
            {
                events?.Dispose();
                events?.Completion.WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
            }
            finally { proxy?.Release(); root.Free(); }
        }
    }

    [TestMethod]
    public void WhenReopenStartsThenTheCloseSourceIsNoLongerSelected()
    {
        if (!OperatingSystem.IsWindows()) Assert.Inconclusive("Requires Windows media playback owner.");
        IndependentMediaIdentity media = IndependentMediaIdentity.Create();
        var resource = new GeneratedMediaPlayerResource(new VideoComposition(() => { }));
        try
        {
            InstallOwner(media, 17, 9);
            Bind(media, resource, direct: true);
            Assert.AreEqual(0, Call(media, 5));
            using var previous = Acquire(resource);
            fixed (char* path = "")
                Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, char*, int>)(*(nint**)media.Pointer)[3])(media.Pointer, path));
            media.Completion.WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
            Assert.AreEqual(0, resource.AcquireSystemFrame(out var reopened));
            using var unexpected = reopened;
            Assert.IsNull(reopened);
            Assert.AreEqual((17u, 9u, MilPixelFormat.Bgr32Bpp, 0u), Read(previous));
        }
        finally
        {
            resource.Release();
            Direct3D9Factory.Release(media.Pointer);
        }
    }

    private static void InstallOwner(IndependentMediaIdentity media, uint width, uint height)
    {
        var owner = new IndependentVideoPlaybackOwner();
        typeof(IndependentVideoPlaybackOwner).GetField("_presenterDisplaySize", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(owner, ((ulong)width << 32) | height);
        SetField(media, "_owner", owner);
        typeof(IndependentMediaIdentity).GetProperty("State", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(media, IndependentMediaState.Paused);
    }

    private static void SetField(IndependentMediaIdentity media, string name, object? value) =>
        typeof(IndependentMediaIdentity).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(media, value);

    private static void Bind(IndependentMediaIdentity media, GeneratedMediaPlayerResource resource, bool direct)
    {
        Direct3D9Factory.AddRef(media.Pointer);
        Assert.AreEqual(0, resource.ProcessCommand(GeneratedProtocolPacketWriter.WriteMediaPlayer(1, (ulong)media.Pointer, direct ? 1 : 0)));
    }

    private static int Call(IndependentMediaIdentity media, int slot) =>
        ((delegate* unmanaged[Stdcall]<nint, int>)(*(nint**)media.Pointer)[slot])(media.Pointer);

    private static bool TakeReady(GeneratedMediaPlayerResource resource)
    {
        Assert.AreEqual(0, resource.BeginComposition(false, out bool ready));
        return ready;
    }

    private static SystemVideoSample Acquire(GeneratedMediaPlayerResource resource)
    {
        Assert.AreEqual(0, resource.AcquireSystemFrame(out var sample));
        Assert.IsNotNull(sample);
        return sample;
    }

    private static (uint Width, uint Height, MilPixelFormat Format, uint Pixel) Read(SystemVideoSample sample)
    {
        nint source = sample.Source;
        nint* table = *(nint**)source;
        uint width = 0, height = 0, pixel = uint.MaxValue;
        MilPixelFormat format = default;
        Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)table[3])(source, &width, &height));
        Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, MilPixelFormat*, int>)table[4])(source, &format));
        Assert.AreEqual(0, Direct3D9BitmapSource.CopyPixels(source, new(0, 0, 1, 1), 4, 4, (nint)(&pixel)));
        return (width, height, format, pixel);
    }

    private static void SettleFailedRefresh(IndependentMediaIdentity media, MediaEventProxy events)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        Type type = typeof(IndependentMediaIdentity);
        object gate = type.GetField("_gate", flags)!.GetValue(media)!;
        object generation;
        bool uiRequested;
        lock (gate)
        {
            generation = type.GetField("_sourceGeneration", flags)!.GetValue(media)!;
            uiRequested = (bool)type.GetMethod("PrepareCloseSourceRefresh", flags)!.Invoke(media, null)!;
            // Exercise the failed-result settlement, not the allocator or an actual OOM.
            type.GetMethod("SettleCloseSourceRefresh", flags)!.Invoke(media, [unchecked((int)0x8007000E), (nint)0, events]);
        }
        type.GetMethod("NotifyCloseSourceRefresh", flags)!.Invoke(media, [generation, uiRequested, events]);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static void DisposeClient(EventProxyDescriptor* descriptor) { }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int Receive(EventProxyDescriptor* descriptor, byte* packet, uint length)
    {
        var packets = (List<(uint, int)>)GCHandle.FromIntPtr((nint)descriptor->Handle).Target!;
        packets.Add((*(uint*)packet, *(int*)(packet + 4)));
        return 0;
    }
}
