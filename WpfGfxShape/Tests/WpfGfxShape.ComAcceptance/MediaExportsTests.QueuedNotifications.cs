using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
    private const uint QueuedOpened = 1, QueuedPrerolled = 11, QueuedNewFrame = 13;

    /// <summary>Compares real event-queue delivery after releasing the player in each native library.</summary>
    [TestMethod]
    [Timeout(150000)]
    public void WhenMediaOwnerIsReleasedThenAdmittedAndQueuedNotificationsAreBothDelivered()
    {
        string original = AcceptancePaths.OriginalDll, candidate = AcceptancePaths.AotDll;
        Assert.IsFalse(string.Equals(original, candidate, StringComparison.OrdinalIgnoreCase));
        string originalHash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(original)));
        string candidateHash = AcceptancePaths.ValidateIdentity();
        Assert.AreNotEqual(originalHash, candidateHash);

        string fixture = Path.Combine(Path.GetTempPath(), $"wpf-queued-notifications-{Guid.NewGuid():N}.avi");
        WriteSolidVideo(fixture);
        var reference = ObserveQueuedNotifications(original, originalHash, fixture, candidate: false);
        var replacement = ObserveQueuedNotifications(candidate, candidateHash, fixture, candidate: true);
        Assert.AreEqual((1, 0, 1, 1), reference, "Original: Opened/Prerolled at release, then after drain.");
        Assert.AreEqual(reference, replacement, "Candidate must match original delivery counts.");
    }

    private (int OpenedAtRelease, int PrerolledAtRelease, int OpenedAfterDrain, int PrerolledAfterDrain)
        ObserveQueuedNotifications(string path, string hash, string fixture, bool candidate)
    {
        _ = typeof(System.Windows.Media.MediaPlayer).Assembly.Location;
        int apartment = CoInitializeEx(0, 2);
        Assert.IsTrue(apartment >= 0 || apartment == unchecked((int)0x80010106));
        nint factory = 0, proxy = 0, media = 0;
        bool descriptorAccepted = false, shutdownCalled = false;
        var probe = new QueuedNotificationProbe();
        GCHandle root = default;
        uint[] atRelease = [];
        long position = 0, length = 0;
        uint? originalProxyReferences = null;
        delegate* unmanaged[Stdcall]<nint, int> shutdown = null;
        try
        {
            // Like the media factory tests, keep the module mapped while native workers may unwind.
            nint module = NativeLibrary.Load(path);
            char[] moduleName = new char[32768];
            fixed (char* name = moduleName)
            {
                uint count = QueuedNotificationModuleName(module, name, (uint)moduleName.Length);
                Assert.IsTrue(count > 0 && count < (uint)moduleName.Length, path);
                Assert.AreEqual(path, new string(name, 0, (int)count), ignoreCase: true);
            }

            var createFactory = (delegate* unmanaged[Stdcall]<nint*, uint, int>)NativeLibrary.GetExport(module, "MILCreateFactory");
            var createProxy = (delegate* unmanaged[Stdcall]<Descriptor*, nint*, int>)NativeLibrary.GetExport(module, "MILCreateEventProxy");
            var createMedia = (delegate* unmanaged[Stdcall]<nint, nint, byte, nint*, int>)NativeLibrary.GetExport(module, "MILFactoryCreateMediaPlayer");
            var open = (delegate* unmanaged[Stdcall]<nint, char*, int>)NativeLibrary.GetExport(module, "MILMediaOpen");
            var rate = (delegate* unmanaged[Stdcall]<nint, double, int>)NativeLibrary.GetExport(module, "MILMediaSetRate");
            var getPosition = (delegate* unmanaged[Stdcall]<nint, long*, int>)NativeLibrary.GetExport(module, "MILMediaGetPosition");
            var getLength = (delegate* unmanaged[Stdcall]<nint, long*, int>)NativeLibrary.GetExport(module, "MILMediaGetMediaLength");
            shutdown = (delegate* unmanaged[Stdcall]<nint, int>)NativeLibrary.GetExport(module, "MILMediaShutdown");

            Assert.AreEqual(0, createFactory(&factory, 0x200184C0));
            Assert.AreNotEqual((nint)0, factory);
            root = GCHandle.Alloc(probe);
            Descriptor descriptor = new() { Dispose = &DisposeQueuedNotificationProbe, Raise = &ObserveQueuedNotification, Handle = (nuint)GCHandle.ToIntPtr(root) };
            int proxyResult = createProxy(&descriptor, &proxy);
            descriptorAccepted = proxyResult >= 0;
            Assert.AreEqual(0, proxyResult);
            Assert.AreNotEqual((nint)0, proxy);
            Assert.AreEqual(0, createMedia(factory, proxy, 1, &media));
            Assert.AreNotEqual((nint)0, media);
            fixed (char* url = fixture) Assert.AreEqual(0, open(media, url));
            Assert.IsTrue(probe.Opened.Task.Wait(TimeSpan.FromSeconds(15)), "Opened did not enter the native descriptor.");
            Assert.AreEqual(0, rate(media, 1));

            // Candidate: ObserveOpenAsync submits 11 before releasing the player gate or
            // starting deferred playback; BeginPlay also stops on a failed preroll submission.
            // This source is never sought: advancement to its positive duration proves playback
            // passed submission of 11, not that the EOS notification (7) has already been queued.
            // Its CreateCom wrapper retains the public proxy once, regardless of queue depth.
            // Original: keep EOS plus distinct event references on the public proxy (caller,
            // media owner, active Opened and at least two later items), not a lone AddRef.
            var addRef = (delegate* unmanaged[Stdcall]<nint, uint>)(*(void***)proxy)[1];
            var releaseProxy = (delegate* unmanaged[Stdcall]<nint, uint>)(*(void***)proxy)[2];
            bool reachedQueueBarrier = false;
            var deadline = Stopwatch.StartNew();
            do
            {
                Assert.AreEqual(0, getLength(media, &length));
                Assert.AreEqual(0, getPosition(media, &position));
                if (length > 0 && position >= length)
                {
                    if (!candidate)
                    {
                        _ = addRef(proxy);
                        originalProxyReferences = releaseProxy(proxy);
                    }
                    reachedQueueBarrier = candidate || originalProxyReferences is >= 5;
                    if (reachedQueueBarrier) break;
                }
                Thread.Yield();
            } while (deadline.Elapsed < TimeSpan.FromSeconds(20));
            Assert.IsTrue(reachedQueueBarrier, "Could not establish that Prerolled was queued while Opened was blocked.");
            Assert.IsFalse(probe.OpenedExited.Task.IsCompleted, "Opened left before the queue barrier.");

            // Normal shutdown uses the playback apartment in WMP, not the event proxy's
            // process-exit shutdown lock. The callback watchdog makes a blocked shutdown fail.
            shutdownCalled = true;
            Assert.AreEqual(0, shutdown(media));
            uint remaining = ((delegate* unmanaged[Stdcall]<nint, uint>)(*(void***)media)[2])(media);
            media = 0;
            Assert.AreEqual(0u, remaining, "The test must return the last player reference before opening the gate.");
            _ = releaseProxy(proxy);
            proxy = 0;
            atRelease = probe.Deliveries.ToArray();
            Assert.IsFalse(probe.OpenedExited.Task.IsCompleted, "Opened left before shutdown and release completed.");
            probe.Continue.TrySetResult();
            Assert.IsTrue(probe.Disposed.Task.Wait(TimeSpan.FromSeconds(15)), "The descriptor was not disposed after the queued references drained.");
            uint[] drained = probe.Deliveries.ToArray();
            Assert.IsFalse(drained.Contains(QueuedNewFrame), $"{path}: NewFrame was delivered without a composition resource or a UI frame request.");
            int openedAtRelease = atRelease.Count(kind => kind == QueuedOpened);
            int prerolledAtRelease = atRelease.Count(kind => kind == QueuedPrerolled);
            int openedAfterDrain = drained.Count(kind => kind == QueuedOpened);
            int prerolledAfterDrain = drained.Count(kind => kind == QueuedPrerolled);
            TestContext.WriteLine($"{(candidate ? "candidate" : "original")}: admitted Opened(1)={openedAtRelease}->{openedAfterDrain}; queued Prerolled(11)={prerolledAtRelease}->{prerolledAfterDrain}");
            return (openedAtRelease, prerolledAtRelease, openedAfterDrain, prerolledAfterDrain);
        }
        finally
        {
            probe.Continue.TrySetResult();
            if (media != 0 && !shutdownCalled) _ = shutdown(media);
            Release(media);
            Release(proxy);
            Release(factory);
            if (root.IsAllocated && !descriptorAccepted && !probe.Disposed.Task.IsCompleted) root.Free();
            if (apartment >= 0) CoUninitialize();
            TestContext.WriteLine($"{path}; SHA256={hash}; fixture={fixture}; position={position}/{length}; originalProxyRefs={originalProxyReferences?.ToString() ?? "not sampled"}; admitted at release=[{string.Join(",", atRelease)}]; observed=[{string.Join(",", probe.Deliveries.ToArray())}]; descriptorDisposed={probe.Disposed.Task.IsCompleted}");
        }
    }

    private sealed class QueuedNotificationProbe
    {
        internal readonly ConcurrentQueue<uint> Deliveries = new();
        internal readonly TaskCompletionSource Opened = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource OpenedExited = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource Disposed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int ObserveQueuedNotification(Descriptor* descriptor, byte* data, uint size)
    {
        if (size < sizeof(uint)) return unchecked((int)0x80070057);
        var probe = (QueuedNotificationProbe)GCHandle.FromIntPtr((nint)descriptor->Handle).Target!;
        uint kind = *(uint*)data;
        probe.Deliveries.Enqueue(kind);
        if (kind != QueuedOpened || !probe.Opened.TrySetResult()) return 0;
        try { return probe.Continue.Task.Wait(TimeSpan.FromSeconds(50)) ? 0 : unchecked((int)0x800705B4); }
        finally { probe.OpenedExited.TrySetResult(); }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static void DisposeQueuedNotificationProbe(Descriptor* descriptor)
    {
        GCHandle root = GCHandle.FromIntPtr((nint)descriptor->Handle);
        var probe = (QueuedNotificationProbe)root.Target!;
        root.Free();
        probe.Disposed.TrySetResult();
    }

    [DllImport("kernel32.dll", EntryPoint = "GetModuleFileNameW", ExactSpelling = true)]
    private static extern uint QueuedNotificationModuleName(nint module, char* path, uint size);
}
