using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed unsafe class EventProxyShutdownTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenShutdownRunsOnAnotherThreadThenItReturnsAfterTheCallbackExits(bool processExit)
    {
        var scenario = new Scenario(processExit, reentrant: false);
        bool callbackExitedAtReturn = false;
        int shutdownResult = -1;
        Thread closer = new(() =>
        {
            shutdownResult = scenario.Shutdown();
            callbackExitedAtReturn = scenario.CallbackExited.Task.IsCompleted;
        }) { IsBackground = true };

        try
        {
            Assert.AreEqual(0, scenario.Events.RaiseEvent(1));
            Assert.IsTrue(scenario.Entered.Task.Wait(Timeout));
            closer.Start();
            // The closer has no other wait. Observe it blocked (or returned) before releasing the callback.
            Assert.IsTrue(SpinWait.SpinUntil(() => !closer.IsAlive ||
                (closer.ThreadState & ThreadState.WaitSleepJoin) != 0, Timeout));
            Assert.IsTrue(closer.IsAlive, "Shutdown returned while the callback was held.");
        }
        finally
        {
            scenario.Proceed.TrySetResult();
            if ((closer.ThreadState & ThreadState.Unstarted) == 0)
                Assert.IsTrue(closer.Join(Timeout), "Shutdown could not finish after the callback was released.");
            if (scenario.Entered.Task.IsCompleted)
                Assert.IsTrue(scenario.CallbackExited.Task.Wait(Timeout), "The callback could not reenter the owner or identity.");
        }

        using (scenario)
        {
            Assert.AreEqual((0, true), (shutdownResult, callbackExitedAtReturn));
            Assert.AreEqual(0, scenario.Proxy.RaiseEvent(ReadOnlySpan<byte>.Empty));
            Assert.AreEqual(1, scenario.Calls);
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenCallbackReentersShutdownThenItReturnsAndSuppressesNestedDelivery(bool processExit)
    {
        var scenario = new Scenario(processExit, reentrant: true);
        Assert.AreEqual(0, scenario.Events.RaiseEvent(1));
        Assert.IsTrue(scenario.CallbackExited.Task.Wait(Timeout), "Reentrant shutdown blocked the callback.");
        using (scenario)
        {
            Assert.AreEqual((0, 0, 1), (scenario.ShutdownResult, scenario.NestedRaiseResult, scenario.Calls));
        }
    }

    [TestMethod]
    public void WhenTwoThreadsDispatchThenCallbacksRunSerially()
    {
        var scenario = new Scenario(processExit: false, reentrant: false);
        int secondResult = -1;
        // The test owns the proxy until both dispatches have finished.
        Thread second = new(() => secondResult = scenario.Proxy.RaiseEvent(ReadOnlySpan<byte>.Empty))
        {
            IsBackground = true
        };
        try
        {
            Assert.AreEqual(0, scenario.Events.RaiseEvent(1));
            Assert.IsTrue(scenario.Entered.Task.Wait(Timeout));
            second.Start();
            Assert.IsTrue(SpinWait.SpinUntil(() => !second.IsAlive ||
                (second.ThreadState & ThreadState.WaitSleepJoin) != 0, Timeout));
            Assert.IsTrue(second.IsAlive, "The second dispatch returned before the first callback was released.");
            Assert.AreEqual(1, Volatile.Read(ref scenario.Calls));
        }
        finally
        {
            scenario.Proceed.TrySetResult();
            if ((second.ThreadState & ThreadState.Unstarted) == 0)
                Assert.IsTrue(second.Join(Timeout));
            scenario.Events.Dispose();
            Assert.IsTrue(scenario.Events.Completion.Wait(Timeout));
            scenario.Dispose();
        }

        Assert.AreEqual((0, 2), (secondResult, scenario.Calls));
    }

    private sealed class Scenario : IDisposable
    {
        internal readonly TaskCompletionSource Entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource Proceed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource CallbackExited = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly IndependentMediaIdentity _media = IndependentMediaIdentity.Create();
        private readonly bool _processExit;
        private readonly bool _reentrant;
        internal readonly EventProxy Proxy;
        internal readonly MediaEventProxy Events;
        internal int Calls;
        internal int ShutdownResult = -1;
        internal int NestedRaiseResult = -1;

        internal Scenario(bool processExit, bool reentrant)
        {
            _processExit = processExit;
            _reentrant = reentrant;
            GCHandle root = GCHandle.Alloc(this);
            EventProxyDescriptor descriptor = new()
            {
                Dispose = &DisposeDescriptor,
                RaiseEvent = &EventProxyShutdownTests.Receive,
                Handle = (nuint)GCHandle.ToIntPtr(root)
            };
            Assert.AreEqual(0, EventProxy.Create(descriptor, out EventProxy? proxy));
            Proxy = proxy!;
            Assert.AreEqual(0, MediaEventProxy.Create(Proxy, out MediaEventProxy? events));
            Events = events!;
            if (_processExit) Assert.AreEqual(0, _media.AttachEvents(Proxy));
        }

        internal int Shutdown()
        {
            if (_processExit)
            {
                nint self = _media.Pointer;
                return ((delegate* unmanaged[Stdcall]<nint, int>)(*(nint**)self)[23])(self);
            }

            Events.Shutdown();
            return 0;
        }

        internal int Receive()
        {
            if (Interlocked.Increment(ref Calls) != 1) return 0;
            Entered.TrySetResult();
            if (_reentrant)
            {
                ShutdownResult = Shutdown();
                NestedRaiseResult = Proxy.RaiseEvent(ReadOnlySpan<byte>.Empty);
            }
            else
            {
                Proceed.Task.GetAwaiter().GetResult();
                // Detect inversion if a closer keeps the owner or identity lock while draining.
                _ = Events.CallbacksInFlight;
                _ = _media.Completion;
            }
            CallbackExited.TrySetResult();
            return 0;
        }

        public void Dispose()
        {
            Events.Dispose();
            nint self = _media.Pointer;
            ((delegate* unmanaged[Stdcall]<nint, uint>)(*(nint**)self)[2])(self);
            Proxy.Release();
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int Receive(EventProxyDescriptor* descriptor, byte* bytes, uint length)
        => ((Scenario)GCHandle.FromIntPtr((nint)descriptor->Handle).Target!).Receive();

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static void DisposeDescriptor(EventProxyDescriptor* descriptor)
        => GCHandle.FromIntPtr((nint)descriptor->Handle).Free();
}