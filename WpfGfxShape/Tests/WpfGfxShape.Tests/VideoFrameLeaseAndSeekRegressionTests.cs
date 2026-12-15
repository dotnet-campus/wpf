using WpfGfxShape.Core;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

public sealed partial class MediaFoundationResourceTests
{
    [TestMethod]
    public async Task M01_0028_WhenNextSoftwareFramePublishesThenBorrowedPixelsStayReadable()
    {
        const long redPts = 19_000_000;
        const long bluePts = 20_000_000;
        const string redPixels = "0000FFFF0000FFFF";
        const string bluePixels = "FF0000FFFF0000FF";
        TimeSpan timeout = TimeSpan.FromSeconds(15);
        string input = WriteFrameRegressionAvi("m01-0028");
        GeneratedMediaPlayerResource resource = new();
        IndependentVideoPlaybackOwner player = new();
        TaskCompletionSource<Task> pausedOnRed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<Task> pausedOnBlue = new(TaskCreationOptions.RunContinuationsAsynchronously);
        player.FrameReady += pts =>
        {
            if (pts == redPts) pausedOnRed.SetResult(player.SetPlayingAsync(false));
            if (pts == bluePts) pausedOnBlue.SetResult(player.SetPlayingAsync(false));
        };

        try
        {
            resource.BindIndependentPlayer(player);
            await player.OpenAsync(input).WaitAsync(timeout);
            await player.SetPlayingAsync(true).WaitAsync(timeout);
            await pausedOnRed.Task.Unwrap().WaitAsync(timeout);
            using SystemVideoSample red = AcquireFrameRegressionLease(resource);
            Assert.AreEqual((redPts, redPixels), (red.Timestamp, ReadFrameRegressionPixels(red)));
            int publishedOnRed = player.PublishedFrames;

            await player.SetPlayingAsync(true).WaitAsync(timeout);
            await pausedOnBlue.Task.Unwrap().WaitAsync(timeout);
            using SystemVideoSample blue = AcquireFrameRegressionLease(resource);
            Assert.AreEqual(publishedOnRed + 1, player.PublishedFrames);
            Assert.AreEqual((bluePts, bluePixels), (blue.Timestamp, ReadFrameRegressionPixels(blue)));
            Assert.AreEqual((redPts, redPixels), (red.Timestamp, ReadFrameRegressionPixels(red)));
            Assert.AreEqual(0, red.Close());
            Assert.AreEqual((bluePts, bluePixels), (blue.Timestamp, ReadFrameRegressionPixels(blue)));
        }
        finally
        {
            try { await player.CloseAsync().WaitAsync(timeout); }
            finally { resource.Release(); }
        }
    }

    [TestMethod]
    public async Task M01_0030_WhenSeekCompletesWithDecodedOldFramePendingThenOnlyNewFramesPublish()
    {
        const long frameInterval = 1_000_000;
        const long seekPts = 25_000_000;
        const long nextPts = seekPts + frameInterval;
        const string bluePixels = "FF0000FFFF0000FF";
        TimeSpan timeout = TimeSpan.FromSeconds(15);
        string input = WriteFrameRegressionAvi("m01-0030");
        GeneratedMediaPlayerResource resource = new();
        IndependentVideoPlaybackOwner player = new();
        List<(long Epoch, long Pts)> notifications = [];
        TaskCompletionSource<Task> pausedOnFirst = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<Task> pausedOnSeekTarget = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<Task> pausedOnNext = new(TaskCreationOptions.RunContinuationsAsynchronously);
        player.FrameReady += pts =>
        {
            notifications.Add((player.Epoch, pts));
            if (pts == 0)
                pausedOnFirst.TrySetResult(player.SetPlayingAsync(false));
            else if (pts == seekPts)
                pausedOnSeekTarget.TrySetResult(player.SetPlayingAsync(false));
            else if (pts == nextPts)
                pausedOnNext.TrySetResult(player.SetPlayingAsync(false));
        };

        long oldEpoch, newEpoch;
        try
        {
            resource.BindIndependentPlayer(player);
            await player.OpenAsync(input).WaitAsync(timeout);
            await player.SetPlayingAsync(true).WaitAsync(timeout);
            await pausedOnFirst.Task.Unwrap().WaitAsync(timeout);
            oldEpoch = player.Epoch;
            // While paused, preroll completes only after the real reader has supplied a pending frame.
            await player.PrerollAsync().WaitAsync(timeout);
            Assert.AreEqual((1, 0L), (player.PublishedFrames, player.LastTimestamp));

            await player.SeekAsync(seekPts).WaitAsync(timeout);
            newEpoch = player.Epoch;
            Assert.AreEqual(oldEpoch + 1, newEpoch);
            Assert.AreEqual(1, player.PublishedFrames, "Completing the seek must not publish the pending old frame.");

            await player.SetPlayingAsync(true).WaitAsync(timeout);
            await pausedOnSeekTarget.Task.Unwrap().WaitAsync(timeout);
            using (SystemVideoSample target = AcquireFrameRegressionLease(resource))
                Assert.AreEqual((seekPts, bluePixels), (target.Timestamp, ReadFrameRegressionPixels(target)));

            await player.SetPlayingAsync(true).WaitAsync(timeout);
            await pausedOnNext.Task.Unwrap().WaitAsync(timeout);
            using SystemVideoSample next = AcquireFrameRegressionLease(resource);
            Assert.AreEqual((nextPts, bluePixels), (next.Timestamp, ReadFrameRegressionPixels(next)));
        }
        finally
        {
            try { await player.CloseAsync().WaitAsync(timeout); }
            finally { resource.Release(); }
        }

        CollectionAssert.AreEqual(new[] { (oldEpoch, 0L), (newEpoch, seekPts), (newEpoch, nextPts) }, notifications);
        Assert.AreEqual(notifications.Count, player.PublishedFrames);
        Assert.IsTrue(player.ClosedReader?.Cleanup.Any(entry => entry.StartsWith("OnFlush+callbackDrain:epoch=", StringComparison.Ordinal)) == true);
    }

    private static string WriteFrameRegressionAvi(string caseId)
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Results", caseId, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string input = Path.Combine(root, "source.avi");
        WriteSourceReaderAvi(input);
        return input;
    }

    private static SystemVideoSample AcquireFrameRegressionLease(GeneratedMediaPlayerResource resource)
    {
        Assert.AreEqual(0, resource.AcquireSystemFrame(out SystemVideoSample? sample));
        Assert.IsNotNull(sample);
        return sample;
    }

    private static unsafe string ReadFrameRegressionPixels(SystemVideoSample sample)
    {
        nint source = sample.Source;
        byte[] pixels = new byte[8];
        fixed (byte* destination = pixels)
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, nint, uint, uint, byte*, int>)(*(void***)source)[7])
                (source, 0, 8, 8, destination));
        return Convert.ToHexString(pixels);
    }
}
