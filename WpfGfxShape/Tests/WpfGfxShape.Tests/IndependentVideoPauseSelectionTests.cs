using WpfGfxShape.Core;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

public sealed partial class MediaFoundationResourceTests
{
    [TestMethod]
    [DataRow(0L, "0000FFFF0000FFFF")]
    [DataRow(20_000_000L, "FF0000FFFF0000FF")]
    public async Task M01_0029_WhenPausedScrubSuppliesAnEqualPtsThenThatFrameIsReadable(long pts, string pixels)
    {
        TimeSpan timeout = TimeSpan.FromSeconds(15);
        string input = WritePauseSelectionAvi("m01-0029");
        IndependentVideoPlaybackOwner player = new();
        List<long> notifications = [];
        player.FrameReady += notifications.Add;
        try
        {
            await player.OpenAsync(input).WaitAsync(timeout);
            await player.SetPlayingAsync(false).WaitAsync(timeout);
            await player.SeekAsync(pts, scrub: true).WaitAsync(timeout);

            // ReturnMixSample rechooses at the mixed sample's own PTS; zero is a valid sample time.
            Assert.AreEqual<(long, string)?>((pts, pixels), ReadPauseSelection(player));
        }
        finally
        {
            await player.CloseAsync().WaitAsync(timeout);
        }

        CollectionAssert.AreEqual(new[] { pts }, notifications);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task M01_0029_WhenNoScrubAndOnlyFutureFrameIsDecodedThenKeepEligibleRetainedFrameOrNone(bool retain)
    {
        const long target = 19_500_000;
        const long future = 20_000_000;
        TimeSpan timeout = TimeSpan.FromSeconds(15);
        string input = WritePauseSelectionAvi("m01-0029");
        IndependentVideoPlaybackOwner player = new();
        List<long> notifications = [];
        player.FrameReady += notifications.Add;

        try
        {
            await player.OpenAsync(input).WaitAsync(timeout);
            if (retain)
            {
                await player.SeekAsync(0, scrub: true).WaitAsync(timeout);
                Assert.AreEqual<(long, string)?>((0L, "0000FFFF0000FFFF"), ReadPauseSelection(player));
            }

            await player.SeekAsync(0, stop: true).WaitAsync(timeout);
            await player.SetPlayingAsync(false).WaitAsync(timeout);
            await player.SeekAsync(target).WaitAsync(timeout);
            await player.PrerollAsync().WaitAsync(timeout);
            var whileFrozen = ReadPauseSelection(player);

            // Resume without another seek to witness the pending sample's real PTS, not LastTimestamp.
            Assert.AreEqual(future, (await ResumeThroughFirstPauseSelectionFrameAsync(player, timeout)).Pts);
            Assert.AreEqual<(long, string)?>((future, "FF0000FFFF0000FF"), ReadPauseSelection(player));

            // StopToPauseFreeze disallows looking forward; a sample reserved by flush is still eligible.
            Assert.AreEqual<(long, string)?>(retain ? (0L, "0000FFFF0000FFFF") : null, whileFrozen);
        }
        finally
        {
            await player.CloseAsync().WaitAsync(timeout);
        }

        long[] expected = retain ? [0, future] : [future];
        CollectionAssert.AreEqual(expected, notifications);
    }

    [TestMethod]
    [DataRow(false, false)]
    [DataRow(true, false)]
    [DataRow(false, true)]
    [DataRow(true, true)]
    public async Task M01_0029_WhenClockPausesBeforeFirstTickThenSelectOnlyAnAlreadyReadyFrame(bool preroll, bool retain)
    {
        const long target = 19_500_000;
        const long future = 20_000_000;
        const long next = 21_000_000;
        TimeSpan timeout = TimeSpan.FromSeconds(15);
        string input = WritePauseSelectionAvi("m01-0029");
        IndependentVideoPlaybackOwner player = new();
        List<long> notifications = [];
        player.FrameReady += notifications.Add;
        (long, string)? retained = retain ? (0L, "0000FFFF0000FFFF") : null;
        try
        {
            await player.OpenAsync(input).WaitAsync(timeout);
            if (retain)
                await player.SeekAsync(0, scrub: true).WaitAsync(timeout);
            await player.SeekAsync(target).WaitAsync(timeout);
            if (preroll)
                await player.PrerollAsync().WaitAsync(timeout);
            Assert.AreEqual(retained, ReadPauseSelection(player));

            // Queue both controls on the owner so the running clock can pause before Tick
            // publishes the first sample. No clock or decoded sample is injected.
            Task start = Task.CompletedTask;
            Task pause = Task.CompletedTask;
            await QueuePauseSelectionControlsAsync(player, () =>
            {
                Assert.AreEqual<long?>(preroll ? future : null, ReadDecodedPauseSelectionPts(player));
                start = player.SetPlayingAsync(true, double.Epsilon);
                pause = player.SetPlayingAsync(false);
            }).WaitAsync(timeout);
            await start.WaitAsync(timeout);
            await pause.WaitAsync(timeout);

            Assert.AreEqual(target, player.Position100ns);
            Assert.AreEqual<(long, string)?>(preroll ? (future, "FF0000FFFF0000FF") : retained, ReadPauseSelection(player));
            CollectionAssert.AreEqual(retain ? new[] { 0L } : Array.Empty<long>(), notifications);
            var resumed = await ResumeThroughFirstPauseSelectionFrameAsync(player, timeout, rate: 0.125);
            Assert.AreEqual(preroll ? next : future, resumed.Pts);
            if (preroll)
                Assert.IsTrue(resumed.Position >= next, $"Frame {next} was presented at position {resumed.Position}.");
        }
        finally
        {
            await player.CloseAsync().WaitAsync(timeout);
        }
    }

    [TestMethod]
    public async Task M01_0029_WhenClockPausesWithPastAndFutureReadyThenKeepThePastFrame()
    {
        const long past = 19_000_000;
        const long future = 20_000_000;
        TimeSpan timeout = TimeSpan.FromSeconds(15);
        string input = WritePauseSelectionAvi("m01-0029");
        IndependentVideoPlaybackOwner player = new();
        TaskCompletionSource<Task> nextDecoded = new(TaskCreationOptions.RunContinuationsAsynchronously);
        player.FrameReady += pts =>
        {
            if (pts == past)
                nextDecoded.SetResult(player.PrerollAsync());
        };

        try
        {
            await player.OpenAsync(input).WaitAsync(timeout);
            await player.SeekAsync(past).WaitAsync(timeout);
            await player.SetPlayingAsync(true, 0.000001).WaitAsync(timeout);
            // The AVI's next sample is blue at 2 s, and preroll completes after it is decoded.
            await nextDecoded.Task.Unwrap().WaitAsync(timeout);
            Task pause = Task.CompletedTask;
            await QueuePauseSelectionControlsAsync(player, () =>
            {
                Assert.AreEqual<long?>(future, ReadDecodedPauseSelectionPts(player));
                pause = player.SetPlayingAsync(false);
            }).WaitAsync(timeout);
            await pause.WaitAsync(timeout);

            Assert.IsTrue(player.Position100ns >= past && player.Position100ns < future);
            Assert.AreEqual<(long, string)?>((past, "0000FFFF0000FFFF"), ReadPauseSelection(player));
        }
        finally
        {
            await player.CloseAsync().WaitAsync(timeout);
        }
    }

    [TestMethod]
    [DataRow(false, false, false, 0, 0)]
    [DataRow(true, true, false, 1, 0)]
    [DataRow(true, false, false, 0, 1)]
    [DataRow(true, true, true, 1, 1)]
    public async Task M01_0029_WhenClockPausesThenRouteCompositionAndUiNotification(
        bool bind, bool direct, bool requestUi, int expectedPasses, int expectedEvents)
    {
        const long target = 19_500_000;
        const long future = 20_000_000;
        TimeSpan timeout = TimeSpan.FromSeconds(15);
        string input = WritePauseSelectionAvi("m01-0029");
        IndependentMediaIdentity media = IndependentMediaIdentity.Create();
        ControlEvents events = new(media);
        nint proxy = CreateControlProxy(events);
        int passes = 0;
        GeneratedMediaPlayerResource resource = new(new VideoComposition(() => Interlocked.Increment(ref passes)));
        try
        {
            Assert.AreEqual(0, media.AttachEvents(proxy));
            Assert.AreEqual(0, IdentityOpen(media.Pointer, input));
            await media.Completion.WaitAsync(timeout);
            var player = media.Owner;
            Assert.IsNotNull(player);
            await player.SeekAsync(target).WaitAsync(timeout);
            await player.PrerollAsync().WaitAsync(timeout);
            if (bind)
            {
                Assert.AreEqual(2u, IdentityRef(media.Pointer, 1));
                Assert.AreEqual(0, resource.ProcessCommand(GeneratedProtocolPacketWriter.WriteMediaPlayer(
                    1, unchecked((ulong)media.Pointer), direct ? 1 : 0)));
            }
            if (requestUi) Assert.AreEqual(0, IdentityUiRequest(media.Pointer));
            await FencePrerollEventsAsync(timeout);
            int initialPasses = Volatile.Read(ref passes);
            int initialEvents = events.Kinds.Count;

            // Both controls run before Tick can consume the pending frame.
            await QueuePauseSelectionControlsAsync(player, () =>
            {
                Assert.AreEqual(0, IdentityRate(media.Pointer, double.Epsilon));
                Assert.AreEqual(0, IdentityRate(media.Pointer, 0));
            }).WaitAsync(timeout);
            await media.Completion.WaitAsync(timeout);
            await FencePrerollEventsAsync(timeout);
            Assert.AreEqual(IndependentMediaState.Paused, media.State);

            Assert.AreEqual<(long, string)?>((future, "FF0000FFFF0000FF"), ReadPauseSelection(player));
            Assert.AreEqual(target, player.Position100ns);
            Assert.AreEqual(expectedPasses, Volatile.Read(ref passes) - initialPasses);
            CollectionAssert.AreEqual(Enumerable.Repeat(13u, expectedEvents).ToArray(), events.Kinds.Skip(initialEvents).ToArray());
            Assert.AreEqual(requestUi ? 1L : 0L, media.UiConsumedGeneration);
        }
        finally
        {
            resource.Release();
            try
            {
                IdentityCall(media.Pointer, 5);
                await media.Completion.WaitAsync(timeout);
            }
            finally
            {
                IdentityRef(media.Pointer, 2);
                ReleaseControlProxy(proxy);
            }
        }
    }

    /// <summary>Checks ordinary playback notification routing through real video resources and the event FIFO.</summary>
    [TestMethod]
    [DataRow(false, false, false)]
    [DataRow(false, false, true)]
    [DataRow(true, true, false)]
    [DataRow(true, true, true)]
    [DataRow(true, false, false)]
    [DataRow(true, false, true)]
    public async Task WhenVideoPlaysThenCompositionAndUiNotificationsFollowTheResourceRouteAsync(
        bool bind, bool direct, bool requestUi)
    {
        TimeSpan timeout = TimeSpan.FromSeconds(15);
        string input = WritePauseSelectionAvi("frame-notification-route");
        IndependentMediaIdentity media = IndependentMediaIdentity.Create();
        ControlEvents events = new(media);
        nint proxy = CreateControlProxy(events);
        int passes = 0;
        int changeCount = 0;
        GeneratedMediaPlayerResource resource = new(new VideoComposition(() => Interlocked.Increment(ref passes)));
        var atEnd = new TaskCompletionSource<(int Passes, int Changes, uint[] Events)>(TaskCreationOptions.RunContinuationsAsynchronously);
        events.BeforeClose = () => atEnd.SetResult((Volatile.Read(ref passes), resource.ChangeCount - changeCount, events.Kinds.ToArray()));
        try
        {
            Assert.AreEqual(0, media.AttachEvents(proxy));
            Assert.AreEqual(0, IdentityOpen(media.Pointer, input));
            await media.Completion.WaitAsync(timeout);
            IndependentVideoPlaybackOwner? player = media.Owner;
            Assert.IsNotNull(player);
            if (bind)
            {
                Assert.AreEqual(2u, IdentityRef(media.Pointer, 1));
                Assert.AreEqual(0, resource.ProcessCommand(GeneratedProtocolPacketWriter.WriteMediaPlayer(
                    1, unchecked((ulong)media.Pointer), direct ? 1 : 0)));
            }
            changeCount = resource.ChangeCount;
            if (requestUi) Assert.AreEqual(0, IdentityUiRequest(media.Pointer));

            Assert.AreEqual(0, IdentityRate(media.Pointer, 1));
            await events.Ended.Task.WaitAsync(timeout);
            var observed = await atEnd.Task.WaitAsync(timeout);
            int frames = player.PublishedFrames;
            Assert.IsTrue(frames > 1);
            Assert.AreEqual((long)frames, media.UiFrameGeneration);
            Assert.AreEqual(requestUi ? 1L : 0L, media.UiConsumedGeneration);
            Assert.AreEqual(bind && direct ? frames : 0, observed.Passes);
            Assert.AreEqual(bind ? frames : 0, observed.Changes);
            int uiFrames = bind && !direct ? frames : requestUi ? 1 : 0;
            CollectionAssert.AreEqual(new uint[] { 1, 11 }.Concat(Enumerable.Repeat(13u, uiFrames)).Append(7u).ToArray(), observed.Events);
        }
        finally
        {
            resource.Release();
            try
            {
                IdentityCall(media.Pointer, 5);
                await media.Completion.WaitAsync(timeout);
            }
            finally
            {
                IdentityRef(media.Pointer, 2);
                ReleaseControlProxy(proxy);
            }
        }
    }

    // Reflection only provides an owner-thread checkpoint; frame selection uses the real controls and acquisition.
    private const System.Reflection.BindingFlags PauseSelectionMemberFlags =
        System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;

    private static Task QueuePauseSelectionControlsAsync(IndependentVideoPlaybackOwner player, Action controls)
    {
        var enqueue = typeof(IndependentVideoPlaybackOwner).GetMethod("Enqueue", PauseSelectionMemberFlags);
        Assert.IsNotNull(enqueue);
        return enqueue.CreateDelegate<Func<Action, Task>>(player)(controls);
    }

    private static long? ReadDecodedPauseSelectionPts(IndependentVideoPlaybackOwner player)
    {
        var pending = typeof(IndependentVideoPlaybackOwner).GetField("_pending", PauseSelectionMemberFlags);
        var timestamp = typeof(IndependentVideoPlaybackOwner).GetField("_pendingTimestamp", PauseSelectionMemberFlags);
        Assert.IsNotNull(pending);
        Assert.IsNotNull(timestamp);
        return pending.GetValue(player) is null ? null : (long?)timestamp.GetValue(player);
    }

    private static async Task<(long Pts, long Position)> ResumeThroughFirstPauseSelectionFrameAsync(
        IndependentVideoPlaybackOwner player, TimeSpan timeout, double rate = 1)
    {
        TaskCompletionSource<(long Pts, long Position, Task Pause)> first = new(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnFrame(long pts)
        {
            if (!first.Task.IsCompleted)
                first.SetResult((pts, player.Position100ns, player.SetPlayingAsync(false)));
        }

        player.FrameReady += OnFrame;
        try
        {
            await player.SetPlayingAsync(true, rate).WaitAsync(timeout);
            var frame = await first.Task.WaitAsync(timeout);
            await frame.Pause.WaitAsync(timeout);
            return (frame.Pts, frame.Position);
        }
        finally
        {
            player.FrameReady -= OnFrame;
        }
    }

    private static string WritePauseSelectionAvi(string caseId)
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Results", caseId, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string input = Path.Combine(root, "source.avi");
        WriteSourceReaderAvi(input);
        return input;
    }

    private static (long Pts, string Pixels)? ReadPauseSelection(IndependentVideoPlaybackOwner player)
    {
        int result = player.Frames.Acquire(out var sample);
        using (sample)
        {
            Assert.AreEqual(0, result);
            return sample is null ? null : (sample.Timestamp, ReadClosedLease(sample));
        }
    }
}
