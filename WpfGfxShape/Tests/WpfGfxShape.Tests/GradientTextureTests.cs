using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class GradientTextureTests
{
    [TestMethod]
    public void WhenAlphaDiffersThenTheTexelIsPremultipliedAfterStraightColorInterpolation()
    {
        RealizedGradientStop[] stops = [new(0, new(0.25f, 1, 0, 0)), new(1, new(0.75f, 0, 0, 1))];
        var texture = GradientTexture.Create(stops, Values(new(1, 0), MilGradientSpreadMethod.Repeat),
            false, default, GeneratedImageTransform.Identity);

        Assert.IsNotNull(texture);
        CollectionAssert.AreEqual(new uint[] { 0x80400040 }, texture.Texels.ToArray());
    }

    [TestMethod]
    public void WhenInterpolationIsLinearScRgbThenTheMidpointIsConvertedToSrgbAfterInterpolation()
    {
        RealizedGradientStop[] stops = [new(0, new(1, 0, 0, 0)), new(1, new(1, 1, 1, 1))];
        var values = Values(new(1, 0), MilGradientSpreadMethod.Repeat) with
        {
            ColorMode = MilColorInterpolationMode.ScRgbLinearInterpolation
        };
        var texture = GradientTexture.Create(stops, values, false, default, GeneratedImageTransform.Identity);

        Assert.IsNotNull(texture);
        CollectionAssert.AreEqual(new uint[] { 0xffbcbcbc }, texture.Texels.ToArray());
    }

    [TestMethod]
    public void WhenPadHasCoincidentBoundaryStopsThenItUsesDifferentInsideAndOutsideColors()
    {
        RealizedGradientStop[] stops = [new(0, new(1, 1, 0, 0)), new(1, new(1, 0, 1, 0)),
            new(0, new(1, 0, 0, 1)), new(1, new(1, 1, 1, 1))];
        var texture = GradientTexture.Create(stops, Values(new(4, 0), MilGradientSpreadMethod.Pad),
            false, default, GeneratedImageTransform.Identity);

        Assert.IsNotNull(texture);
        Assert.AreEqual((8, 0xffff0000u, 0xffffffffu, 0xff0015eau),
            (texture.Texels.Length, texture.Sample(-1, 0), texture.Sample(4, 0), texture.Texels[1]));
    }

    [TestMethod]
    public void WhenRadialReflectHasAnOffsetFocusThenItUsesTheFocusAndMirrorsTheTexels()
    {
        RealizedGradientStop[] stops = [new(0, new(1, 1, 0, 0)), new(1, new(1, 0, 0, 1))];
        var values = Values(default, MilGradientSpreadMethod.Reflect) with { RadiusX = 4, RadiusY = 2, Origin = new(1, 0) };
        var texture = GradientTexture.Create(stops, values, true, default, GeneratedImageTransform.Identity);

        Assert.IsNotNull(texture);
        Assert.AreEqual((8, true, 0f, 3.5f, texture.Texels[0], texture.Texels[3]),
            (texture.Texels.Length, texture.IsFocal, texture.GetTexelPosition(1, 0), texture.GetTexelPosition(4, 0),
                texture.Texels[7], texture.Texels[4]));
    }

    [TestMethod]
    public unsafe void WhenRendererDrawsGradientTwiceThenEachPassWritesItsClippedPixels()
    {
        RealizedGradientStop[] red = [new(0, new(1, 1, 0, 0)), new(1, new(1, 1, 0, 0))];
        RealizedGradientStop[] blue = [new(0, new(1, 0, 0, 1)), new(1, new(1, 0, 0, 1))];
        var values = Values(new(2, 0), MilGradientSpreadMethod.Pad);
        var first = GradientTexture.Create(red, values, false, default, GeneratedImageTransform.Identity);
        var second = GradientTexture.Create(blue, values, false, default, GeneratedImageTransform.Identity);
        Assert.IsNotNull(first);
        Assert.IsNotNull(second);
        uint* pixels = stackalloc uint[] { 0, 0, 0, 0 };
        using var renderer = new Direct3D9SoftwareImageRenderer((byte*)pixels, 16, 8, 2, 2);
        var context = new SoftwareImageDrawingContext(GeneratedImageTransform.Identity, new(0, 0, 1, 2), 1, MilCompositingMode.SourceCopy);

        int firstResult = renderer.DrawGradient(first, null, context);
        int secondResult = renderer.DrawGradient(second, null, context with { AliasedClip = new(1, 0, 2, 1) });

        Assert.AreEqual((0, 0, 0xffff0000u, 0xff0000ffu, 0xffff0000u, 0u),
            (firstResult, secondResult, pixels[0], pixels[1], pixels[2], pixels[3]));
    }

    [TestMethod]
    public unsafe void WhenGradientTargetStrideIsTooSmallThenNoPixelsAreWrittenAndAnotherPassCanStart()
    {
        RealizedGradientStop[] stops = [new(0, new(1, 1, 0, 0)), new(1, new(1, 1, 0, 0))];
        var gradient = GradientTexture.Create(stops, Values(new(2, 0), MilGradientSpreadMethod.Pad),
            false, default, GeneratedImageTransform.Identity);
        Assert.IsNotNull(gradient);
        uint* pixels = stackalloc uint[] { 1, 2, 3, 4 };
        using var renderer = new Direct3D9SoftwareImageRenderer((byte*)pixels, 16, 4, 2, 2);
        var context = new SoftwareImageDrawingContext(GeneratedImageTransform.Identity, new(0, 0, 2, 2), 1, MilCompositingMode.SourceCopy);

        int first = renderer.DrawGradient(gradient, null, context);
        int retry = renderer.DrawGradient(gradient, null, context);

        Assert.AreEqual((Direct3D9Factory.InvalidArgumentHResult, Direct3D9Factory.InvalidArgumentHResult, 1u, 2u, 3u, 4u),
            (first, retry, pixels[0], pixels[1], pixels[2], pixels[3]));
    }

    private static GradientBrushValues Values(MilPoint2D end, MilGradientSpreadMethod spread)
        => new(1, default, end, default, 0, 0, MilColorInterpolationMode.SRgbLinearInterpolation,
            MilBrushMappingMode.Absolute, spread, GeneratedImageTransform.Identity, GeneratedImageTransform.Identity);
}
