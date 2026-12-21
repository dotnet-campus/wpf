using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class MediaProgressCacheTests
{
    [TestMethod]
    public void WhenSecondReadFailsThenFirstValueSurvivesAndTicketDoesNotComplete()
    {
        const int error = unchecked((int)0x80004005);
        var cache = new MediaProgressCache();
        var ticket = new TaskCompletionSource();
        var sequence = new List<string>();
        int failure = 0;
        cache.Refresh(ticket, download =>
        {
            sequence.Add(download ? "download" : "buffer");
            return download ? (0, 0.37) : (error, 0);
        }, () => { sequence.Add("position"); return 72; }, hr => failure = hr);

        Assert.AreEqual((false, error, (0.37, 0d, 0L)), (ticket.Task.IsCompleted, failure, cache.Read(ticket.Task, 0)));
        CollectionAssert.AreEqual(new[] { "download", "buffer" }, sequence);
    }

    [TestMethod]
    public void WhenDownloadReadFailsThenOtherReadsAreNotAttemptedAndPriorValuesSurvive()
    {
        const int error = unchecked((int)0x80004005);
        var cache = new MediaProgressCache();
        cache.Refresh(new TaskCompletionSource(), _ => (0, 0.42), () => 12, _ => Assert.Fail());
        var ticket = new TaskCompletionSource();
        var channels = new List<bool>();
        cache.Refresh(ticket, download => { channels.Add(download); return (error, 0); },
            () => throw new InvalidOperationException(), hr => Assert.AreEqual(error, hr));
        CollectionAssert.AreEqual(new[] { true }, channels);
        Assert.AreEqual((false, (0.42, 0.42, 12L)), (ticket.Task.IsCompleted, cache.Read(ticket.Task, 0)));
    }

    [TestMethod]
    public void WhenRefreshSucceedsThenPositionIsLastAndOnlyItsOwnTicketCompletes()
    {
        var cache = new MediaProgressCache();
        var completed = new TaskCompletionSource();
        var pending = new TaskCompletionSource();
        var sequence = new List<string>();
        cache.Refresh(completed, download =>
        {
            sequence.Add(download ? "download" : "buffer");
            return (0, download ? 0.45 : 0.85);
        }, () => { sequence.Add("position"); return 72; }, _ => Assert.Fail("Unexpected failure."));

        Assert.AreEqual((true, false, (0.45, 0.85, 72L), (0.45, 0.85, 72L)),
            (completed.Task.IsCompleted, pending.Task.IsCompleted, cache.Read(completed.Task, 0), cache.Read(pending.Task, 0)));
        CollectionAssert.AreEqual(new[] { "download", "buffer", "position" }, sequence);
    }

    [TestMethod]
    public void WhenNewSourceTimesOutThenItDoesNotReadRetiredSourceValues()
    {
        var cache = new MediaProgressCache();
        var published = new TaskCompletionSource();
        long oldGeneration = cache.Generation;
        cache.Refresh(published, _ => (0, 0.37), () => 42, _ => Assert.Fail("Unexpected failure."));
        cache.OverrideWithZero();
        var oldTicket = new TaskCompletionSource();
        cache.Refresh(oldTicket, _ => (0, 0.99), () => 99, _ => Assert.Fail("Unexpected failure."), oldGeneration);
        Assert.AreEqual((false, (0d, 0d, 42L), (0.37, 0.37, 42L)),
            (oldTicket.Task.IsCompleted, cache.Read(oldTicket.Task, 0), cache.Read(published.Task, 0)));
    }

    [TestMethod]
    [DataRow(true, false)]
    [DataRow(false, false)]
    [DataRow(true, true)]
    [DataRow(false, true)]
    public void WhenOldGetterResumesAfterSourceChangeThenItReadsTheCurrentChannelTimeoutView(bool download, bool completed)
    {
        var cache = new MediaProgressCache();
        long oldGeneration = cache.Generation;
        var oldTicket = new TaskCompletionSource();
        cache.Refresh(new TaskCompletionSource(), _ => (0, 0.25), () => 1, _ => Assert.Fail(), oldGeneration);

        cache.OverrideWithZero();
        var currentTicket = new TaskCompletionSource();
        cache.Refresh(currentTicket, _ => (0, 0.45), () => 2, _ => Assert.Fail(), cache.Generation);
        cache.Refresh(oldTicket, _ => (0, 0.99), () => 3, _ => Assert.Fail(), oldGeneration);

        Assert.AreEqual((false, 0.45), (oldTicket.Task.IsCompleted, cache.ReadProgress(download, oldGeneration, completed)));
    }

    [TestMethod]
    public void WhenOldBufferGetterResumesAfterOnlyDownloadPublishesThenItsZeroOverrideRemains()
    {
        var cache = new MediaProgressCache();
        long oldGeneration = cache.Generation;
        cache.Refresh(new TaskCompletionSource(), _ => (0, 0.25), () => 1, _ => Assert.Fail(), oldGeneration);
        cache.OverrideWithZero();
        cache.Refresh(new TaskCompletionSource(), download => download ? (0, 0.45) : (unchecked((int)0x80004005), 0),
            () => 2, _ => { }, cache.Generation);

        Assert.AreEqual((0.45, 0d), (cache.ReadProgress(true, oldGeneration, completed: true),
            cache.ReadProgress(false, oldGeneration, completed: true)));
    }

    [TestMethod]
    public void WhenOpeningRefreshRunsAfterOpenedThenItCannotOverwritePublishedStatistics()
    {
        var cache = new MediaProgressCache();
        long opening = cache.Generation;
        var oldTicket = new TaskCompletionSource();
        cache.InvalidatePendingRefreshes();
        var liveTicket = new TaskCompletionSource();
        cache.Refresh(liveTicket, download => (0, download ? 0.45 : 0.85), () => 72,
            _ => Assert.Fail(), cache.Generation);
        cache.Refresh(oldTicket, _ => (0, 0d), () => 0, _ => Assert.Fail(), opening);
        Assert.AreEqual((false, (0.45, 0.85, 72L)), (oldTicket.Task.IsCompleted, cache.Read(liveTicket.Task, 0)));
    }

    [TestMethod]
    [DataRow(unchecked((int)0xc00d36ba), true)]
    [DataRow(unchecked((int)0x80004002), true)]
    [DataRow(unchecked((int)0x80004005), false)]
    public void WhenNetworkServiceRespondsThenUnavailableIsDistinctFromFailure(int hr, bool unavailable)
    {
        Assert.AreEqual(unavailable, MediaFoundationSourceReader.IsNetworkStatisticUnavailable(hr));
    }

    [TestMethod]
    [DataRow((ushort)19, 37u, 0, 0.37)]
    [DataRow((ushort)3, 37u, 0, 0.37)]
    [DataRow((ushort)3, uint.MaxValue, unchecked((int)0xc00d36e6), 0d)]
    [DataRow((ushort)11, 1u, unchecked((int)0xc00d36e6), 0d)]
    [DataRow((ushort)19, 101u, unchecked((int)0xc00d36e6), 0d)]
    public void WhenNetworkStatisticIsReadThenOnlyAnActualPercentageIsPublished(ushort type, uint raw, int expectedHr, double expected)
    {
        var hr = MediaFoundationSourceReader.DecodeNetworkProgress(0, type, raw, out double value);
        Assert.AreEqual((expectedHr, expected), (hr, value));
    }
}
