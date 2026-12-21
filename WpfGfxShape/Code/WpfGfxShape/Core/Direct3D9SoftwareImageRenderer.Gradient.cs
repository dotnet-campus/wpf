namespace WpfGfxShape.Core;

internal sealed unsafe partial class Direct3D9SoftwareImageRenderer
{
    private int _gradientOutputX, _gradientOutputY;

    internal bool SupportsGradient => !_floating;

    internal int DrawGradient(GradientTexture gradient, SoftwareImageCoverage? coverage, SoftwareImageDrawingContext context,
        int outputX = 0, int outputY = 0)
    {
        if (!SupportsGradient || context.CompositingMode is not (MilCompositingMode.SourceCopy or MilCompositingMode.SourceOver))
            return Direct3D9Factory.NotImplementedHResult;
        if (_realizeBitmap is not null) return Direct3D9Factory.WgxInvalidCallHResult;
        if (context.GeometryMask is { } mask)
            coverage = coverage is null ? mask : SoftwareImageCoverage.Combine(coverage, mask, MilCombineMode.Intersect);
        _context = context with { Gradient = gradient, GeometryMask = coverage };
        _gradientOutputX = outputX;
        _gradientOutputY = outputY;
        _realizeBitmap = DrawGradientLocked;
        try
        {
            return _surface.DrawPath(context.AliasedClip ?? TargetBounds,
                hasFillBrush: true, hasPen: false, hasStrokeBrush: false);
        }
        finally
        {
            _realizeBitmap = null;
            _drawClip = default;
            _context = default;
            _gradientOutputX = _gradientOutputY = 0;
        }
    }

    private int DrawGradientLocked()
    {
        var clip = _drawClip;
        int result = _surface.SetupPipeline(MilPixelFormat.Pbgra32Bpp, 0, _context.Antialias, false,
            CompositingMode, (uint)(clip.Right - clip.Left));
        if (result < 0) return result;
        for (int y = clip.Top; y < clip.Bottom; y++)
        {
            result = _surface.OutputSpan(y, clip.Left, clip.Right);
            if (result < 0) return result;
        }
        return 0;
    }

    private void BlendGradientSpan(GradientTexture gradient, byte[] destination, int offset, uint count, int x, int y)
    {
        var mask = _context.GeometryMask;
        bool antialias = _context.Antialias;
        bool copy = CompositingMode == MilCompositingMode.SourceCopy;
        x += _gradientOutputX;
        y += _gradientOutputY;
        for (uint i = 0; i < count; i++, x++, offset += 4)
        {
            int coverage = mask is null ? 64 : antialias ? mask.GetCoverage(x, y) : mask.GetAliasedCoverage(x, y);
            if (coverage == 0) continue;
            uint sample = gradient.Sample(x, y);
            int alpha = ((byte)(sample >> 24) * coverage + 32) >> 6;
            for (int channel = 0; channel < 4; channel++)
            {
                int value = ((byte)(sample >> (channel * 8)) * coverage + 32) >> 6;
                destination[offset + channel] = copy ? (byte)value
                    : (byte)Math.Min(255, value + (destination[offset + channel] * (255 - alpha) + 127) / 255);
            }
        }
    }
}
