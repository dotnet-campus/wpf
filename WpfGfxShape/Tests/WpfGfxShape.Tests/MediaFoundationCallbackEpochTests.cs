using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed unsafe class MediaFoundationCallbackEpochTests
{
    private static void Read(MediaFoundationReaderCallback callback, int status, uint flags, long timestamp)
    {
        nint pointer = callback.Pointer;
        ((delegate* unmanaged[Stdcall]<nint, int, uint, uint, long, nint, int>)(*(nint**)pointer)[3])
            (pointer, status, 0, flags, timestamp, 0);
    }

    private static void Flush(MediaFoundationReaderCallback callback)
    {
        nint pointer = callback.Pointer;
        ((delegate* unmanaged[Stdcall]<nint, uint, int>)(*(nint**)pointer)[4])(pointer, 0);
    }

    [TestMethod]
    public void WhenOnFlushArrivesWithReadInFlightThenFenceWaitsForCallbackExit()
    {
        var callback = new MediaFoundationReaderCallback();
        using var entered = new ManualResetEventSlim();
        using var resume = new ManualResetEventSlim();
        callback.ReadCallbackAdmitted = () => { entered.Set(); resume.Wait(TimeSpan.FromSeconds(5)); };
        var thread = new Thread(() => Read(callback, 0, 0, 0));
        try
        {
            thread.Start();
            Assert.IsTrue(entered.Wait(TimeSpan.FromSeconds(5)));
            callback.BeginFlush();
            Flush(callback);
            Assert.IsFalse(callback.FlushCompletion.IsCompleted);
        }
        finally
        {
            resume.Set();
            thread.Join();
            callback.ReleaseOwner();
        }
    }

    [TestMethod]
    public void WhenFlushCompletesThenNextEpochCanReceiveEndOfStream()
    {
        var callback = new MediaFoundationReaderCallback();
        try
        {
            callback.BeginFlush();
            Flush(callback);
            callback.EndFlush();
            Read(callback, 0, 2, 123);
            int hr = callback.WaitSample(out _, out uint flags, out long timestamp, out nint sample);
            Assert.AreEqual((0, 2u, 123L, (nint)0, 1L, false),
                (hr, flags, timestamp, sample, callback.Epoch, callback.Closing));
        }
        finally { callback.ReleaseOwner(); }
    }

    [TestMethod]
    public void WhenSecondFlushStartsThenPreviousCompletionCannotSatisfyFence()
    {
        var callback = new MediaFoundationReaderCallback();
        try
        {
            callback.BeginFlush();
            Flush(callback);
            callback.EndFlush();
            callback.BeginFlush();
            Assert.IsFalse(callback.FlushCompletion.IsCompleted);
        }
        finally { callback.ReleaseOwner(); }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenSeekFlushIsRejectedThenTheNextIndependentRequestCallsNative(bool submitAnotherSeek)
    {
        var callback = new MediaFoundationReaderCallback();
        var reader = (MediaFoundationSourceReader)Activator.CreateInstance(typeof(MediaFoundationSourceReader),
            BindingFlags.Instance | BindingFlags.NonPublic, null, [callback], null)!;
        nint* table = stackalloc nint[11];
        table[2] = (nint)(delegate* unmanaged[Stdcall]<nint, uint>)&ReleaseReader;
        table[10] = (nint)(delegate* unmanaged[Stdcall]<nint, uint, int>)&FlushReader;
        nint* instance = stackalloc nint[] { (nint)table, callback.Pointer, 0, 0 };
        typeof(MediaFoundationSourceReader).GetField("_reader", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(reader, (nint)instance);

        int rejected;
        int? next = null;
        bool completedOnRejection;
        using (reader)
        {
            rejected = reader.BeginFlush();
            completedOnRejection = reader.PendingFlush!.IsCompleted;
            if (submitAnotherSeek) next = reader.BeginFlush();
        }

        Assert.AreEqual((unchecked((int)0xc00d36b2), false, submitAnotherSeek ? (int?)0 : null, 2, 1, 1),
            (rejected, completedOnRejection, next, (int)instance[2], callback.FlushCallbacks, (int)instance[3]));
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint ReleaseReader(nint reader)
    {
        ((nint*)reader)[3]++;
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int FlushReader(nint reader, uint stream)
    {
        nint* instance = (nint*)reader;
        if (++instance[2] == 1) return unchecked((int)0xc00d36b2);
        nint callback = instance[1];
        return ((delegate* unmanaged[Stdcall]<nint, uint, int>)(*(nint**)callback)[4])(callback, stream);
    }

    [TestMethod]
    public void WhenFailedReadCompletesThenOriginalHresultIsPreserved()
    {
        var callback = new MediaFoundationReaderCallback();
        try
        {
            Read(callback, unchecked((int)0x80070002), 0, 0);
            Assert.AreEqual(unchecked((int)0x80070002), callback.WaitSample(out _, out _, out _, out _));
        }
        finally { callback.ReleaseOwner(); }
    }

    [TestMethod]
    public void WhenTwoCallbacksArriveThenOnlyFirstCompletionIsQueued()
    {
        var callback = new MediaFoundationReaderCallback();
        try
        {
            Read(callback, 0, 0x100, 12);
            Read(callback, 0, 2, 99);
            callback.WaitSample(out _, out uint flags, out long timestamp, out _);
            Assert.AreEqual((0x100u, 12L), (flags, timestamp));
        }
        finally { callback.ReleaseOwner(); }
    }

    [TestMethod]
    public void WhenClosedCallbackArrivesThenReadStaysCancelled()
    {
        var callback = new MediaFoundationReaderCallback();
        try
        {
            callback.RequestClose();
            Read(callback, 0, 2, 0);
            Assert.AreEqual(unchecked((int)0x800704c7), callback.WaitSample(out _, out _, out _, out _));
        }
        finally { callback.ReleaseOwner(); }
    }

    [TestMethod]
    public void WhenReadArrivesDuringFlushThenItCannotCompleteNewEpoch()
    {
        var callback = new MediaFoundationReaderCallback();
        try
        {
            callback.BeginFlush();
            Read(callback, 0, 0, 10);
            Flush(callback);
            callback.EndFlush();
            Read(callback, 0, 2, 20);
            callback.WaitSample(out _, out _, out long timestamp, out _);
            Assert.AreEqual(20L, timestamp);
        }
        finally { callback.ReleaseOwner(); }
    }
}
