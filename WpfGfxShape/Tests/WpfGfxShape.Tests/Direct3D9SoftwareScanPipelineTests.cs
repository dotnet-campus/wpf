using System.Runtime.Versioning;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
[SupportedOSPlatform("windows5.1.2600")]
public sealed class Direct3D9SoftwareScanPipelineTests
{
    private static SoftwareImageDrawingContext Context(MilCompositingMode mode = MilCompositingMode.SourceCopy) =>
        new(GeneratedImageTransform.Identity, null, 0, mode);

    [TestMethod]
    [DataRow(false, 0x80800000u)]
    [DataRow(true, 0xff80007fu)]
    public void WhenRenderingThenScanUsesCurrentCompositingMode(bool over, uint expected)
    {
        byte[] pixels = BitConverter.GetBytes(0xff0000ffu);
        using var target = new Direct3D9SoftwareRenderTargetSurface(1, 1, new(pixels, 4));
        var mode = over ? MilCompositingMode.SourceOver : MilCompositingMode.SourceCopy;
        int result = target.DrawInfinitePath(Context(mode), GradientTexture.CreateConstant(0x80800000));
        Assert.AreEqual((0, expected), (result, BitConverter.ToUInt32(pixels)));
    }

    [TestMethod]
    public void WhenOutputSpanRunsDuringLockedPathThenDestinationOffsetAndPixelCountUseStrideAndBytesPerPixel()
    {
        byte[] pixels = new byte[80];
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, new(pixels, 24));
        int result = target.DrawInfinitePath(Context() with { AliasedClip = new(1, 2, 4, 3) }, GradientTexture.CreateConstant(0xffffffff));
        byte[] expected = new byte[80];
        Array.Fill(expected, (byte)255, 52, 12);
        Assert.AreEqual(0, result);
        CollectionAssert.AreEqual(expected, pixels);
    }

    [TestMethod]
    [DataRow(-1, 0, 1)]
    [DataRow(0, -1, 0)]
    [DataRow(0, 1, 1)]
    [DataRow(0, 4, 5)]
    [DataRow(3, 0, 1)]
    public void WhenSpanIsOutsideTargetThenNoPixelIsWritten(int y, int xMin, int xMax)
    {
        byte[] pixels = new byte[48];
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, new(pixels, 16));
        var context = Context() with { AliasedClip = new(xMin, y, xMax, y + 1) };
        Assert.AreEqual(0, target.DrawInfinitePath(context, GradientTexture.CreateConstant(0xffffffff)));
        CollectionAssert.AreEqual(new byte[48], pixels);
    }

    [TestMethod]
    public void WhenLockFailsThenPipelineDoesNotWrite()
    {
        var buffer = new Direct3D9SoftwarePixelBuffer(new byte[4], 4);
        using var target = new Direct3D9SoftwareRenderTargetSurface(1, 1, buffer);
        Assert.AreEqual(0, buffer.Lock());
        int result = target.DrawInfinitePath(Context(), GradientTexture.CreateConstant(0xffffffff));
        Assert.AreEqual((Direct3D9Factory.WgxInvalidCallHResult, 0u), (result, BitConverter.ToUInt32(buffer.Pixels)));
        buffer.Unlock();
    }

    [TestMethod]
    public void WhenTwoDrawsUseDifferentSourcesThenSecondScanDoesNotRetainTheFirst()
    {
        byte[] pixels = new byte[4];
        using var target = new Direct3D9SoftwareRenderTargetSurface(1, 1, new(pixels, 4));
        Assert.AreEqual(0, target.DrawInfinitePath(Context(), GradientTexture.CreateConstant(0xff123456)));
        Assert.AreEqual(0, target.DrawInfinitePath(Context(), GradientTexture.CreateConstant(0xff112233)));
        Assert.AreEqual(0xff112233u, BitConverter.ToUInt32(pixels));
    }

    [TestMethod]
    [DataRow(false, 255)]
    [DataRow(true, 128)]
    public void WhenCoverageCutsPixelThenAntialiasingSelectsCoverageOperation(bool antialias, int expectedAlpha)
    {
        byte[] pixels = new byte[4];
        using var target = new Direct3D9SoftwareRenderTargetSurface(1, 1, new(pixels, 4));
        Assert.IsTrue(SoftwareImageCoverage.TryCreate(new(0.5, 0, 1, 1), GeneratedImageTransform.Identity, out var coverage));
        int result = target.DrawPath(Context() with { Antialias = antialias }, coverage, GradientTexture.CreateConstant(0xffffffff));
        Assert.AreEqual((0, expectedAlpha), (result, (int)pixels[3]));
    }

    [TestMethod]
    public void WhenCoverageIsReleasedThenNextInfinitePathUsesFullCoverage()
    {
        byte[] pixels = new byte[4];
        using var target = new Direct3D9SoftwareRenderTargetSurface(1, 1, new(pixels, 4));
        Assert.IsTrue(SoftwareImageCoverage.TryCreate(default, GeneratedImageTransform.Identity, out var empty));
        var white = GradientTexture.CreateConstant(0xffffffff);
        Assert.AreEqual(0, target.DrawPath(Context(), empty, white));
        Assert.AreEqual(0u, BitConverter.ToUInt32(pixels));
        Assert.AreEqual(0, target.DrawInfinitePath(Context(), white));
        Assert.AreEqual(0xffffffffu, BitConverter.ToUInt32(pixels));
    }

    [TestMethod]
    public void WhenInitializationFailsThenRebindingAndRetryUseFreshState()
    {
        var buffer = new Direct3D9SoftwarePixelBuffer(new byte[4], 4);
        using var target = new Direct3D9SoftwareRenderTargetSurface(1, 1, buffer, pixelFormat: MilPixelFormat.Bgr16Bpp565);
        var brush = GradientTexture.CreateConstant(0xff123456);
        int result = target.DrawInfinitePath(Context(), brush);
        Assert.AreEqual((Direct3D9Factory.NotImplementedHResult, false), (result, buffer.IsLocked));
        Assert.AreEqual(0, target.SetSurface(new(1, 1, MilPixelFormat.Pbgra32Bpp, 96, 96)));
        Assert.AreEqual(0, target.DrawInfinitePath(Context(), brush));
        Assert.AreEqual(0xff123456u, BitConverter.ToUInt32(buffer.Pixels));
    }

    [TestMethod]
    public void WhenGlyphTextPipelineSucceedsThenBufferCanBeLockedAgain()
    {
        var buffer = new Direct3D9SoftwarePixelBuffer(new byte[48], 16);
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, buffer, forceClearType: true);
        Assert.AreEqual(0, Direct3D9SoftwareRenderTargetSurfaceTests.DrawSolidGlyphs(target));
        Assert.AreEqual((0x00fd0000u, 0), (BitConverter.ToUInt32(buffer.Pixels), buffer.Lock()));
        buffer.Unlock();
    }

    [TestMethod]
    public void WhenTextIsFollowedByFillThenGlyphMaskDoesNotLeak()
    {
        byte[] pixels = new byte[4];
        using var target = new Direct3D9SoftwareRenderTargetSurface(1, 1, new(pixels, 4));
        Assert.AreEqual(0, Direct3D9SoftwareRenderTargetSurfaceTests.DrawSolidGlyphs(target));
        Assert.AreEqual(0u, BitConverter.ToUInt32(pixels));
        Assert.AreEqual(0, target.DrawInfinitePath(Context(), GradientTexture.CreateConstant(0xffffffff)));
        Assert.AreEqual(0xffffffffu, BitConverter.ToUInt32(pixels));
    }

    [TestMethod]
    public void WhenSurfaceIsDisposedThenSubsequentDrawingIsRejected()
    {
        var target = new Direct3D9SoftwareRenderTargetSurface(1, 1, new(new byte[4], 4));
        var brush = GradientTexture.CreateConstant(0xffffffff);
        Assert.AreEqual(0, target.DrawInfinitePath(Context(), brush));
        target.Dispose();
        target.Dispose();
        Assert.ThrowsExactly<ObjectDisposedException>(() => target.DrawInfinitePath(Context(), brush));
    }
}
