using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class MediaFoundationPixelAspectDiagnosticsTests
{
    /// <summary>Verifies the real H.264 playback path, including a zero natural width.</summary>
    [TestMethod]
    [DataRow(2u, 3u, 42u)]
    [DataRow(1u, 128u, 0u)]
    public async Task WhenPureH264IsOpenedThenOwnerDecodesAcrossSeekAndClosesAsync(uint numerator, uint denominator, uint naturalWidth)
    {
        if (!OperatingSystem.IsWindows()) Assert.Inconclusive("Requires Windows Media Foundation.");
        string input = Path.Combine(Directory.CreateTempSubdirectory("wpfgfx-par-").FullName, "video.mp4");
        Console.WriteLine(input);
        await Task.Run(() => H264Mp4Fixture.Write(input, numerator, denominator)).ConfigureAwait(false);
        TimeSpan timeout = TimeSpan.FromSeconds(10);
        var owner = new IndependentVideoPlaybackOwner();
        try
        {
            await owner.OpenAsync(input, enableH264VideoOnly: true).WaitAsync(timeout).ConfigureAwait(false);
            await owner.PrerollAsync().WaitAsync(timeout).ConfigureAwait(false);
            Assert.AreEqual(((ulong)naturalWidth << 32) | 48u, owner.PresenterDisplaySize);
            Assert.AreEqual((64u, 48u, (bool?)false), (owner.Width, owner.Height, owner.HasAudio));

            await owner.SeekAsync(3_000_000, scrub: true).WaitAsync(timeout).ConfigureAwait(false);
            Assert.AreEqual((1L, 3_000_000L, 1), (owner.Epoch, owner.LastTimestamp, owner.PublishedFrames));

            await owner.PlayAsync(input, _ => { }).WaitAsync(timeout).ConfigureAwait(false);
            Assert.AreEqual(11_000_000L, owner.LastTimestamp);
        }
        finally
        {
            await owner.CloseAsync().WaitAsync(timeout).ConfigureAwait(false);
        }
        var reader = owner.ClosedReader;
        Assert.IsNotNull(reader);
        Assert.AreEqual((1, 1, 0u, (uint?)0), (reader.ShutdownCount, reader.UninitializeCount, reader.ReaderFinalReferences, reader.CallbackFinalReferences));
    }

    /// <summary>Verifies that the playback source still needs to satisfy the probe result.</summary>
    [TestMethod]
    [DataRow(false, false)]
    [DataRow(true, true)]
    public async Task WhenH264LacksMatchingProbeThenRgb32IsNotNegotiatedAsync(bool withAudio, bool probeSignal)
    {
        if (!OperatingSystem.IsWindows()) Assert.Inconclusive("Requires Windows Media Foundation.");
        string input = Path.Combine(Directory.CreateTempSubdirectory("wpfgfx-par-").FullName, "mixed.mp4");
        Console.WriteLine(input);
        var result = await Task.Run(() =>
        {
            H264Mp4Fixture.Write(input, 2, 3, withAudio);
            int probeHr = MediaFoundationAudioReader.ProbeAudioOnlyPcm(input, out bool audioOnly, out bool sourceOpenFailed, out bool h264VideoOnly);
            Assert.AreEqual((0, false, false, !withAudio), (probeHr, audioOnly, sourceOpenFailed, h264VideoOnly));
            MediaFoundationSourceReader? rejected = null;
            int hr = MediaFoundationSourceReader.Create(input, out var reader, captureMetadata: pending => rejected = pending,
                enableH264VideoOnly: probeSignal);
            using (reader)
                return (hr, rejected?.HasAudio, rejected?.Negotiation.ToArray());
        }).ConfigureAwait(false);

        Assert.AreEqual((unchecked((int)0xC00D36B4), (bool?)withAudio), (result.hr, result.Item2));
        Assert.IsNotNull(result.Item3);
        Assert.IsFalse(result.Item3.Any(entry => entry.StartsWith("SetCurrentMediaType:", StringComparison.Ordinal)));
    }
}

public sealed partial class MediaFoundationResourceTests
{
    /// <summary>Verifies that the public probe enables H.264 and publishes PAR-adjusted dimensions.</summary>
    [TestMethod]
    [DataRow(2u, 3u, 42u)]
    [DataRow(1u, 128u, 0u)]
    public async Task WhenPublicVideoPrerollsThenNaturalDimensionsAndPresenceArePublishedAsync(uint numerator, uint denominator, uint width)
    {
        if (!OperatingSystem.IsWindows()) Assert.Inconclusive("Requires Windows Media Foundation.");
        string input = Path.Combine(Directory.CreateTempSubdirectory("wpfgfx-par-").FullName, "video.mp4");
        Console.WriteLine(input);
        await Task.Run(() => H264Mp4Fixture.Write(input, numerator, denominator)).ConfigureAwait(false);
        nint client = IndependentMediaResourceBindingTests.CreateClient(out _, out _, _ => { });
        Assert.AreEqual(0, SystemMediaSource.Create(client, 1, out nint pointer, requireVideoOnly: true));
        var media = IndependentMediaIdentity.Resolve(pointer);
        Assert.IsNotNull(media);
        TimeSpan timeout = TimeSpan.FromSeconds(10);
        try
        {
            Assert.AreEqual(0, IdentityOpen(pointer, input));
            await media.Completion.WaitAsync(timeout).ConfigureAwait(false);
            Assert.AreEqual(IndependentMediaState.Opened, media.State, $"Failure: 0x{media.Failure:X8}");
            Assert.AreEqual((0, width, 0, 48u, 0, (byte)1), ReadNaturalVideoMetadata(pointer));
        }
        finally
        {
            IdentityCall(pointer, 5);
            await media.Completion.WaitAsync(timeout).ConfigureAwait(false);
            IdentityRef(pointer, 2);
            IdentityRef(client, 2);
        }
    }

    private static unsafe (int, uint, int, uint, int, byte) ReadNaturalVideoMetadata(nint pointer)
    {
        nint* table = *(nint**)pointer;
        uint width, height;
        byte video;
        int widthHr = ((delegate* unmanaged[Stdcall]<nint, uint*, int>)table[19])(pointer, &width);
        int heightHr = ((delegate* unmanaged[Stdcall]<nint, uint*, int>)table[18])(pointer, &height);
        int videoHr = ((delegate* unmanaged[Stdcall]<nint, byte*, int>)table[16])(pointer, &video);
        return (widthHr, width, heightHr, height, videoHr, video);
    }
}
