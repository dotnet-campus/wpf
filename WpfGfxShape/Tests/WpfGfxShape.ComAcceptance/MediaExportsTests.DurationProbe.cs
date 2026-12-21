namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
    [TestMethod]
    [DataRow(900_000L, 0L)]
    [DataRow(1_000_000L, 10_000_000L)]
    [DataRow(1_100_000L, 10_000_000L)]
    public void WhenVideoOnlyMp4DurationCrossesOneSecondThenPublicLengthMatchesOriginal(long tailTicks, long expectedTicks)
    {
        string root = NewParRoot();
        Directory.CreateDirectory(root);
        string path = Path.Combine(root, "video.mp4");
        var format = new VideoFormat(64, 48, 1, 128);
        var actual = PixelAspectFixture.WriteAndRead(path, format, frameCount: 10, lastFrameDuration: tailTicks);
        Assert.AreEqual((format, new Guid("34363248-0000-0010-8000-00aa00389b71"), unchecked((int)0xC00D36B3)), actual);
        var original = ObservePar(false, path)[0];
        var candidate = ObservePar(true, path)[0];
        CompareParQueries(original, candidate, new(0, 48, 1));
        Assert.AreEqual(expectedTicks, original.LengthTicks);
        Assert.AreEqual(original.LengthTicks, candidate.LengthTicks);
    }
}
