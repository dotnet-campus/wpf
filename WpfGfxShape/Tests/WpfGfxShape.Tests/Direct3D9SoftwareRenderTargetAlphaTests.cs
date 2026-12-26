using System.Runtime.Versioning;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
[SupportedOSPlatform("windows5.1.2600")]
public sealed class Direct3D9SoftwareRenderTargetAlphaTests
{
    [TestMethod]
    [DataRow((int) MilPixelFormat.Pbgra32Bpp, true)]
    [DataRow((int) MilPixelFormat.Bgr32Bpp, false)]
    public void WhenTargetFormatIsQueriedThenOnlyPremultipliedBgraHasAlpha(int pixelFormat, bool expected)
    {
        using Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget((MilPixelFormat) pixelFormat);

        bool result = renderTarget.HasAlpha();

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void WhenSurfaceIsReboundThenAlphaStateUsesNewTargetFormat()
    {
        using Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(MilPixelFormat.Pbgra32Bpp);

        int result = renderTarget.SetSurface(new(4, 3, MilPixelFormat.Bgr32Bpp, 96, 96));

        Assert.AreEqual((Direct3D9Factory.SuccessHResult, false), (result, renderTarget.HasAlpha()));
    }

    [TestMethod]
    [DataRow(false, false)]
    [DataRow(true, true)]
    public void WhenDrawingGlyphsToAlphaTargetThenClearTypeRequiresForceHint(bool forceClearType, bool expected)
    {
        byte[] pixels = new byte[48];
        using Direct3D9SoftwareRenderTargetSurface renderTarget = new(4, 3, new(pixels, 16), forceClearType: forceClearType);

        int result = Direct3D9SoftwareRenderTargetSurfaceTests.DrawSolidGlyphs(renderTarget);

        Assert.AreEqual((0, expected ? 0x00fd0000u : 0u), (result, BitConverter.ToUInt32(pixels)));
    }

    [TestMethod]
    public void WhenTargetIsDisposedThenAlphaQueryIsRejected()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(MilPixelFormat.Pbgra32Bpp);
        renderTarget.Dispose();

        Action query = () => renderTarget.HasAlpha();

        Assert.ThrowsExactly<ObjectDisposedException>(query);
    }

    private static Direct3D9SoftwareRenderTargetSurface CreateRenderTarget(
        MilPixelFormat pixelFormat) => new(4, 3, new(new byte[48], 16), pixelFormat: pixelFormat);
}
