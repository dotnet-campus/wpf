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

    /// <summary>Verifies that the opt-in does not negotiate RGB32 for H.264 with audio.</summary>
    [TestMethod]
    public async Task WhenH264HasAudioThenVideoOnlyNegotiationStaysDisabledAsync()
    {
        if (!OperatingSystem.IsWindows()) Assert.Inconclusive("Requires Windows Media Foundation.");
        string input = Path.Combine(Directory.CreateTempSubdirectory("wpfgfx-par-").FullName, "mixed.mp4");
        Console.WriteLine(input);
        var result = await Task.Run(() =>
        {
            H264Mp4Fixture.Write(input, 2, 3, withAudio: true);
            MediaFoundationSourceReader? rejected = null;
            int hr = MediaFoundationSourceReader.Create(input, out var reader, captureMetadata: pending => rejected = pending,
                enableH264VideoOnly: true);
            using (reader)
                return (hr, rejected?.HasAudio, rejected?.Negotiation.ToArray());
        }).ConfigureAwait(false);

        Assert.AreEqual((unchecked((int)0xC00D36B4), (bool?)true), (result.hr, result.Item2));
        CollectionAssert.AreEqual(new[] { "GetNativeMediaType:0x00000000", "native.Subtype:34363248-0000-0010-8000-00aa00389b71;validation:0xC00D36B4" }, result.Item3);
    }
}
