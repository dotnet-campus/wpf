namespace WpfGfxShape.Core;

internal sealed class Direct3D9SoftwareScanPipeline
{
    private Direct3D9SoftwareImageRenderer? _renderer;

    internal int InitializeForRendering(MilPixelFormat format, Direct3D9SoftwareImageRenderer renderer)
    {
        if (format is not (MilPixelFormat.Pbgra32Bpp or MilPixelFormat.Bgr32Bpp or MilPixelFormat.Bgra32Bpp or
            MilPixelFormat.Bgr24Bpp or MilPixelFormat.Prgba128BppFloat))
            return Direct3D9Factory.NotImplementedHResult;

        _renderer = renderer;
        return Direct3D9Factory.SuccessHResult;
    }

    internal void Run(byte[] destination, int destinationOffset, uint pixelCount, int x, int y) =>
        _renderer!.RunScan(destination, destinationOffset, pixelCount, x, y);

    internal void ReleaseExpensiveResources() => _renderer = null;

    internal static uint PremultiplyArgb32(uint pixel)
    {
        uint alpha = pixel >> 24;
        uint blue = ((byte)pixel * alpha + 127) / 255;
        uint green = ((byte)(pixel >> 8) * alpha + 127) / 255;
        uint red = ((byte)(pixel >> 16) * alpha + 127) / 255;
        return (alpha << 24) | (red << 16) | (green << 8) | blue;
    }

    internal static unsafe void CopyPbgra32ConstantToBgr24(byte* destination, int pixelCount, uint pixel) =>
        CopyPbgra32ConstantToBgr24(new Span<byte>(destination, checked(pixelCount * 3)), pixel);

    internal static void CopyPbgra32ConstantToBgr24(Span<byte> destination, uint pixel)
    {
        pixel = CopyPbgra32ToOpaqueBgr(pixel);
        while (destination.Length >= 3)
        {
            destination[0] = (byte)pixel;
            destination[1] = (byte)(pixel >> 8);
            destination[2] = (byte)(pixel >> 16);
            destination = destination[3..];
        }
    }

    internal static uint CopyPbgra32ToOpaqueBgr(uint pixel)
    {
        uint alpha = pixel >> 24;
        if (alpha == 0) return 0xff000000u;
        if (alpha == 255) return pixel;

        // Match AlphaDivide_32bppPARGB's truncated 16.16 reciprocal before dropping alpha.
        uint reciprocal = 0xff0000u / alpha;
        uint blue = Math.Min(255u, ((byte)pixel * reciprocal) >> 16);
        uint green = Math.Min(255u, ((byte)(pixel >> 8) * reciprocal) >> 16);
        uint red = Math.Min(255u, ((byte)(pixel >> 16) * reciprocal) >> 16);
        return 0xff000000u | (red << 16) | (green << 8) | blue;
    }

    internal static uint BlendPbgra32OverOpaqueBgr(uint source, uint destination)
    {
        uint alpha = source >> 24;
        if (alpha == 0) return destination;
        if (alpha == 255) return source;

        uint inverse = 255 - alpha;
        uint blue = ((byte)destination * inverse + 127) / 255;
        uint green = ((byte)(destination >> 8) * inverse + 127) / 255;
        uint red = ((byte)(destination >> 16) * inverse + 127) / 255;
        // The native BGR24 scan adds packed RGB after rounding the destination channels.
        return 0xff000000u | (source + ((red << 16) | (green << 8) | blue));
    }
}
