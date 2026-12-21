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

    private static GradientBrushValues Values(MilPoint2D end, MilGradientSpreadMethod spread)
        => new(1, default, end, default, 0, 0, MilColorInterpolationMode.SRgbLinearInterpolation,
            MilBrushMappingMode.Absolute, spread, GeneratedImageTransform.Identity, GeneratedImageTransform.Identity);
}
