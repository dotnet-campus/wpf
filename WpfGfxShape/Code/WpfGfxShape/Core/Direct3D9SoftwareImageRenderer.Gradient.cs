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
        if (_drawKind != DrawKind.None) return Direct3D9Factory.WgxInvalidCallHResult;
        return _surface.DrawPath(context, coverage, gradient, outputX, outputY);
    }

    internal int DrawGradientLocked(GradientTexture gradient, SoftwareImageCoverage? coverage,
        SoftwareImageDrawingContext context, Direct3D9SurfaceRect clip, int outputX, int outputY)
    {
        if (context.GeometryMask is { } mask)
            coverage = coverage is null ? mask : SoftwareImageCoverage.Combine(coverage, mask, MilCombineMode.Intersect);
        _context = context with { Gradient = gradient, GeometryMask = coverage };
        _gradientOutputX = outputX;
        _gradientOutputY = outputY;
        _drawKind = DrawKind.Gradient;
        try
        {
            int result = PrepareLocked(clip);
            if (result < 0 || _drawClip.Right <= _drawClip.Left || _drawClip.Bottom <= _drawClip.Top) return result;
            return DrawGradientLocked();
        }
        finally
        {
            _drawKind = DrawKind.None;
            _drawClip = default;
            _context = default;
            _gradientOutputX = _gradientOutputY = 0;
        }
    }

    private int DrawGradientLocked()
    {
        var clip = _drawClip;
        int result = _surface.SetupPipeline(this);
        if (result < 0) return result;
        for (int y = clip.Top; y < clip.Bottom; y++)
        {
            _surface.OutputSpan(y, clip.Left, clip.Right);
        }
        return 0;
    }

    private void BlendGradientSpan(GradientTexture gradient, byte[] destination, int offset, uint count, int x, int y)
    {
        var mask = _context.GeometryMask;
        bool antialias = _context.Antialias;
        x += _gradientOutputX;
        y += _gradientOutputY;
        for (uint i = 0; i < count; i++, x++, offset += 4)
        {
            int coverage = mask is null ? 64 : antialias ? mask.GetCoverage(x, y) : mask.GetAliasedCoverage(x, y);
            if (coverage == 0) continue;
            BlendBytePixel(destination, offset, gradient.Sample(x, y), coverage);
        }
    }
}
