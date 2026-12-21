using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

public sealed partial class IndependentAudioTests
{
    [TestMethod]
    public void WhenPendingSeekReadThrowsComFailureThenCancellationFallbackCannotReplaceHResult()
    {
        const int failure = unchecked((int)0x80004005);
        var completion = new TaskCompletionSource<int>();

        int hr = WasapiSharedOutput.ReadPendingSeekSample(completion, () =>
        {
            System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(failure, new IntPtr(-1));
            return 0;
        });
        completion.TrySetResult(unchecked((int)0x800704c7));

        Assert.AreEqual((failure, failure), (hr, completion.Task.GetAwaiter().GetResult()));
    }

    [TestMethod]
    public void WhenPendingSeekReadThrowsManagedFailureThenCancellationFallbackCannotReplaceException()
    {
        var failure = new InvalidOperationException();
        var completion = new TaskCompletionSource<int>();

        Assert.ThrowsExactly<InvalidOperationException>(() =>
            WasapiSharedOutput.ReadPendingSeekSample(completion, () => throw failure));
        completion.TrySetResult(unchecked((int)0x800704c7));

        Assert.AreSame(failure, completion.Task.Exception?.InnerException);
    }

    [TestMethod]
    public void WhenConfirmedBufferingEndsThenTheProgressDeadlineStartsAgain()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        bool wasBuffering = false;
        Assert.IsFalse(WasapiSharedOutput.HasProgressTimedOut(clock, ref wasBuffering, true, true, 0));
        Assert.IsFalse(WasapiSharedOutput.HasProgressTimedOut(clock, ref wasBuffering, false, true, 0));
        Assert.IsTrue(WasapiSharedOutput.HasProgressTimedOut(clock, ref wasBuffering, false, true, 0));
    }

    [TestMethod]
    [DataRow(4, false, 2, 2, 1250L)]
    [DataRow(2, false, 2, 0, -1L)]
    [DataRow(2, true, 2, 0, 1000L)]
    public void WhenSeekReceivesAudioThenOnlyUsableSampleOrEosProvidesAnchor(int bytes, bool eos, int offset, int length, long anchor)
    {
        var result = WasapiSharedOutput.TrimSeekSample(1000, 0, bytes, new(1, 8000, 16, 2, false), eos);
        Assert.AreEqual((offset, length, anchor), (result.Offset, result.Buffered, result.Anchor ?? -1));
    }

    [TestMethod]
    public void WhenFlushIsPendingThenItDoesNotReportCancellationUntilClose()
    {
        var callback = new MediaFoundationReaderCallback();
        try
        {
            callback.BeginFlush();
            Assert.AreEqual(1, callback.CompleteFlush());
            callback.RequestClose();
            Assert.AreEqual(unchecked((int)0x800704c7), callback.CompleteFlush());
        }
        finally { callback.ReleaseOwner(); }
    }

    [TestMethod]
    public void WhenAsyncPcmReaderSeeksThenItReadsAudioFromTheNewEpoch()
    {
        string path = Path.Combine(Directory.CreateTempSubdirectory("wpfgfx-async-pcm-").FullName, "source.wav");
        File.WriteAllBytes(path, MakeWave(FixedPcm()));
        using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        int commits = 0;
        Assert.AreEqual(0, MediaFoundationAudioReader.Create(path, out var reader, requireAudioOnlyPcm: true,
            sourceOpened: () => commits++, bufferingChanged: _ => { }, cancellationToken: cancellation.Token));
        Assert.IsNotNull(reader);
        using (reader)
        {
            var buffer = new byte[65536];
            Assert.AreEqual(0, reader.Read(buffer, out int length, out long first, out _, out _));
            Assert.IsTrue(length > 0);
            Assert.AreEqual(0, reader.Seek(20_000_000));
            Assert.AreEqual(0, reader.Read(buffer, out int afterLength, out long after, out _, out _));
            Assert.IsTrue(afterLength > 0);
            Assert.AreEqual((1, 0L, 20_000_000L), (commits, first, after));
            Assert.AreEqual(0, reader.Close());
            CollectionAssert.Contains(reader.Evidence, "callback.Release:0");
        }
    }

    [TestMethod]
    public void WhenPcmCallbackIsHeldThenPollingKeepsOneReadInFlightAndDoesNotSignalEos()
    {
        string path = Path.Combine(Directory.CreateTempSubdirectory("wpfgfx-async-pcm-").FullName, "source.wav");
        File.WriteAllBytes(path, MakeWave(FixedPcm()));
        using var entered = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        Assert.AreEqual(0, MediaFoundationAudioReader.Create(path, out var reader, requireAudioOnlyPcm: true,
            bufferingChanged: _ => { }, cancellationToken: cancellation.Token));
        Assert.IsNotNull(reader);
        using (reader)
        {
            var callback = reader.Callback;
            Assert.IsNotNull(callback);
            callback.ReadCallbackAdmitted = () => { entered.Set(); release.Wait(cancellation.Token); };
            var buffer = new byte[65536];
            try
            {
                Assert.AreEqual(MediaFoundationAudioReader.SamplePending, reader.Read(buffer, out _, out _, out _, out _, wait: false));
                Assert.IsTrue(entered.Wait(TimeSpan.FromSeconds(5)));
                var ticket = callback.ReadCompletion;
                Assert.AreEqual(MediaFoundationAudioReader.SamplePending, reader.Read(buffer, out _, out _, out _, out _, wait: false));
                Assert.AreSame(ticket, callback.ReadCompletion);
                Assert.IsFalse(reader.Ended);
            }
            finally { release.Set(); }
            Assert.AreEqual(0, reader.Read(buffer, out int length, out _, out _, out _));
            Assert.IsTrue(length > 0);
        }
    }

    [TestMethod]
    public void WhenAsyncPcmReaderIsCanceledThenItRejectsReadAndCloses()
    {
        string path = Path.Combine(Directory.CreateTempSubdirectory("wpfgfx-async-pcm-").FullName, "source.wav");
        File.WriteAllBytes(path, MakeWave(FixedPcm()));
        using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        Assert.AreEqual(0, MediaFoundationAudioReader.Create(path, out var reader, requireAudioOnlyPcm: true,
            bufferingChanged: _ => { }, cancellationToken: cancellation.Token));
        Assert.IsNotNull(reader);
        using (reader)
        {
            cancellation.Cancel();
            var hr = reader.Read(new byte[65536], out int length, out _, out _, out _);
            Assert.AreEqual((unchecked((int)0x800704c7), 0), (hr, length));
            Assert.AreEqual(0, reader.Close());
        }
    }
}
