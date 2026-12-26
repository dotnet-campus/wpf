using System.Runtime.InteropServices;
using WpfGfxShape.Abi;

namespace WpfGfxShape.Core;

internal sealed unsafe partial class Direct3D9SoftwareImageRenderer
{
    private SoftwareImageCoverage? _coverage;
    private GeneratedImageTransform _deviceToSource;
    private byte[] _affinePixels = [];
    private int _affineOutputX, _affineOutputY;

    internal sealed class AffineSampling(GeneratedImageTransform worldToDevice) : IDisposable
    {
        internal GeneratedImageTransform WorldToDevice { get; } = worldToDevice;
        internal GeneratedImageTransform DeviceToSource;
        internal byte[] Pixels = [];
        internal uint Width, Height;
        internal bool Opaque;
        internal nint Source;

        public void Dispose()
        {
            Direct3D9Factory.Release(Source);
            Source = 0;
        }
    }

    private bool _glyphTargetLocked;
    private bool _useClearType;

    internal int DrawGlyphsLocked(nint brush, GeneratedGlyphAlpha glyph, Direct3D9SurfaceRect clip, bool useClearType)
    {
        _glyphTargetLocked = true;
        _useClearType = useClearType;
        try
        {
            return BitmapRenderTargetExports.DrawGlyphBrush(this, brush, new(GeneratedImageTransform.Identity,
                clip, 3, MilCompositingMode.SourceOver, GlyphAlpha: glyph));
        }
        finally
        {
            _glyphTargetLocked = false;
            _useClearType = false;
        }
    }

    internal int DrawTransformed(nint source, MilRectD rectangle, SoftwareImageDrawingContext context, bool isMilSource,
        AffineSampling? sampling = null, int outputX = 0, int outputY = 0)
    {
        if (_drawKind != DrawKind.None) return Direct3D9Factory.WgxInvalidCallHResult;
        if (rectangle.Width <= 0 || rectangle.Height <= 0) return 0;
        if (context.SourceCoverage is { } sourceCoverage && (sourceCoverage.Width <= 0 || sourceCoverage.Height <= 0)) return 0;
        if (_glyphTargetLocked)
            return DrawBitmapLocked(source, rectangle, context, context.AliasedClip ?? TargetBounds, isMilSource, sampling, outputX, outputY);
        return _surface.DrawBitmap(source, rectangle, context, isMilSource, sampling, outputX, outputY);
    }

    internal int DrawBitmapLocked(nint source, MilRectD rectangle, SoftwareImageDrawingContext context,
        Direct3D9SurfaceRect clip, bool isMilSource, AffineSampling? sampling, int outputX, int outputY)
    {
        _context = context;
        _drawKind = DrawKind.Affine;
        try
        {
            int result = PrepareLocked(clip);
            if (result < 0 || _drawClip.Right <= _drawClip.Left || _drawClip.Bottom <= _drawClip.Top) return result;
            return RealizeTransformed(source, rectangle, context.WorldToDevice, isMilSource, sampling, outputX, outputY);
        }
        finally
        {
            _drawKind = DrawKind.None;
            _drawClip = default;
            _context = default;
        }
    }

    private bool TryCreateDrawCoverage(MilRectD rectangle, GeneratedImageTransform transform, out SoftwareImageCoverage? coverage)
        => _context.WrapMode == MilBitmapWrapMode.Extend && !_context.ExtendThroughGeometry
            ? SoftwareImageCoverage.TryCreate(_context.SourceCoverage ?? rectangle, transform, out coverage)
            : SoftwareImageCoverage.TryCreate(new(0, 0, _width, _height), GeneratedImageTransform.Identity, out coverage);

    private double NormalizeSample(double coordinate, uint size, bool flip)
    {
        if (_context.WrapMode == MilBitmapWrapMode.Extend) return Math.Clamp(coordinate, 0, size);
        if (_context.WrapMode == MilBitmapWrapMode.Border) return Math.Clamp(coordinate, -1, (double)size + 1);
        double period = size * (flip ? 2d : 1d);
        return coordinate - Math.Floor(coordinate / period) * period;
    }

    private (double X, double Y) SamplePoint(double x, double y)
    {
        var point = _deviceToSource.Apply(x, y);
        return (NormalizeSample(point.X, _sourceWidth, _context.WrapMode is MilBitmapWrapMode.FlipX or MilBitmapWrapMode.FlipXY),
            NormalizeSample(point.Y, _sourceHeight, _context.WrapMode is MilBitmapWrapMode.FlipY or MilBitmapWrapMode.FlipXY));
    }

    private int RealizeTransformed(nint source, MilRectD rectangle, GeneratedImageTransform transform, bool isMilSource, AffineSampling? sampling, int outputX, int outputY)
    {
        if (_floating && _context.WorkingFormat == SoftwareImageWorkingFormat.Native)
            return RealizeFloat(source, rectangle, transform, isMilSource);
        MilRectD bounds = transform.Apply(rectangle);
        if (!_floating && _context.WrapMode == MilBitmapWrapMode.Extend && _context.GeometryMask is null && _context.SourceCoverage is null && ScalingMode != 3 && transform.IsPositiveAxisAligned && bounds.X == Math.Truncate(bounds.X)
            && bounds.Y == Math.Truncate(bounds.Y) && bounds.Width == Math.Truncate(bounds.Width)
            && bounds.Height == Math.Truncate(bounds.Height))
            return Draw(source, bounds, 0, 0, isMilSource);
        if (!TryCreateDrawCoverage(rectangle, transform, out var coverage))
            return Direct3D9Factory.NotImplementedHResult;
        if (!transform.TryInvert(out _)) return 0;
        if (sampling is { Source: not 0 })
        {
            _opaque = sampling.Opaque;
            _affinePixels = sampling.Pixels;
            try { return DrawPrepared(sampling.Source, sampling.Width, sampling.Height); }
            finally { _coverage = null; _affinePixels = []; _source = 0; }
        }
        nint wic = 0, scaler = 0, converter = 0;
        try
        {
            nint input = source;
            int result;
            if (isMilSource)
            {
                result = MilBitmapSourceAdapter.Create(source, out wic);
                if (result < 0) return result;
                input = wic;
            }
            result = GetWicSourceFormat(input, out Guid format);
            if (result < 0) return result;
            uint width, height;
            result = ((delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)(*(void***)source)[3])(source, &width, &height);
            if (result < 0) return result;
            if (width == 0 || height == 0) return 0;
            double sx = rectangle.Width / width, sy = rectangle.Height / height;
            uint filteredWidth = PrefilterSize(width, (float)(sx * Math.Sqrt(transform.ScaleX * transform.ScaleX + transform.M12 * transform.M12)));
            uint filteredHeight = PrefilterSize(height, (float)(sy * Math.Sqrt(transform.M21 * transform.M21 + transform.ScaleY * transform.ScaleY)));
            if ((_context.PrefilterEnabled ?? (ScalingMode is not (1 or 3))) && (filteredWidth != width || filteredHeight != height))
            {
                RecordSoftwareCacheInstallation(source);
                result = BitmapFormatConverter.CreateScaler(input, filteredWidth, filteredHeight, out scaler);
                if (result < 0) return result;
                input = scaler; width = filteredWidth; height = filteredHeight;
                result = GetWicSourceFormat(scaler, out format);
                if (result < 0) return result;
            }
            _opaque = format == new Guid("6fddc324-4e03-4bfe-b185-3d77768dc90e");
            if (!_opaque && format != new Guid("6fddc324-4e03-4bfe-b185-3d77768dc910"))
            {
                if (scaler == 0) RecordSoftwareCacheInstallation(source);
                result = BitmapFormatConverter.Create(input, new("6fddc324-4e03-4bfe-b185-3d77768dc910"), out converter);
                if (result < 0) return result;
                input = converter;
            }
            var sourceToDevice = (sampling?.WorldToDevice ?? transform).Prepend(new(rectangle.Width / width, rectangle.Height / height, rectangle.X, rectangle.Y));
            if (!sourceToDevice.TryInvert(out _deviceToSource)) return 0;
            _affinePixels = new byte[checked((int)width * (int)height * 4)];
            fixed (byte* pixels = _affinePixels)
                result = ((delegate* unmanaged[Stdcall]<nint, nint, uint, uint, byte*, int>)(*(void***)input)[7])(input, 0, checked(width * 4), (uint)_affinePixels.Length, pixels);
            if (result < 0) return result;
            if (sampling is not null)
            {
                Direct3D9Factory.AddRef(input);
                sampling.Source = input;
                sampling.Width = width;
                sampling.Height = height;
                sampling.Opaque = _opaque;
                sampling.Pixels = _affinePixels;
                sampling.DeviceToSource = _deviceToSource;
            }
            return DrawPrepared(input, width, height);
        }
        finally
        {
            _coverage = null; _affinePixels = []; _source = 0;
            Direct3D9Factory.Release(converter); Direct3D9Factory.Release(scaler); Direct3D9Factory.Release(wic);
        }

        int DrawPrepared(nint input, uint width, uint height)
        {
            if (sampling is not null)
            {
                _deviceToSource = sampling.DeviceToSource;
                _affineOutputX = outputX;
                _affineOutputY = outputY;
            }
            _sourceWidth = width; _sourceHeight = height; _source = input; _coverage = coverage;
            try { return FillBitmapPath(); }
            finally { _affineOutputX = _affineOutputY = 0; }
        }
    }

    private int DrawAffineLocked(Direct3D9SurfaceRect clip)
    {
        int result = _surface.SetupPipeline(this);
        if (result < 0) return result;
        for (int y = clip.Top; y < clip.Bottom; y++)
        {
            _surface.OutputSpan(y, clip.Left, clip.Right);
        }
        return 0;
    }

    private void BlendAffineSpan(byte[] destination, int offset, uint count, int x, int y)
    {
        // CBilinearSpan quantizes the IPC matrix before walking a span, not each transformed pixel.
        long m11 = (long)MathF.Round((float)_deviceToSource.ScaleX * 65536);
        long m12 = (long)MathF.Round((float)_deviceToSource.M12 * 65536);
        long m21 = (long)MathF.Round((float)_deviceToSource.M21 * 65536);
        long m22 = (long)MathF.Round((float)_deviceToSource.ScaleY * 65536);
        long dx = (long)MathF.Round(((float)_deviceToSource.X + ((float)_deviceToSource.ScaleX + (float)_deviceToSource.M21) * 0.5f - 0.5f) * 65536);
        long dy = (long)MathF.Round(((float)_deviceToSource.Y + ((float)_deviceToSource.M12 + (float)_deviceToSource.ScaleY) * 0.5f - 0.5f) * 65536);
        long deviceX = (long)x + _affineOutputX, deviceY = (long)y + _affineOutputY;
        long u = deviceX * m11 + deviceY * m21 + dx;
        long v = deviceX * m12 + deviceY * m22 + dy;
        for (uint i = 0; i < count; i++, offset += _floating ? 16 : 4, u += m11, v += m12)
        {
            int coverage = _context.Antialias ? _coverage!.GetCoverage(x + (int)i, y)
                : _coverage!.GetAliasedCoverage(x + (int)i, y);
            if (_context.GeometryMask is { } mask)
                coverage = (coverage * (_context.Antialias ? mask.GetCoverage(x + (int)i, y)
                    : mask.GetAliasedCoverage(x + (int)i, y)) + 32) >> 6;
            if (coverage == 0) continue;
            var texels = Direct3D9SoftwareBilinearSpan.Select64BitFallbackTexels(u, v, _sourceWidth, _sourceHeight, _context.WrapMode);
            uint sample = Direct3D9SoftwareBilinearSpan.InterpolateBilinearArgb(
                ReadAffinePixel(texels.X1, texels.Y1), ReadAffinePixel(texels.X2, texels.Y1),
                ReadAffinePixel(texels.X1, texels.Y2), ReadAffinePixel(texels.X2, texels.Y2), texels.XFraction, texels.YFraction);
            if (ScalingMode == 3)
            {
                var point = SamplePoint(deviceX + i + 0.5, deviceY + 0.5);
                var nearest = Direct3D9SoftwareBilinearSpan.Select64BitFallbackTexels(
                    (long)Math.Floor(point.X) * 65536, (long)Math.Floor(point.Y) * 65536, _sourceWidth, _sourceHeight, _context.WrapMode);
                sample = ReadAffinePixel(nearest.X1, nearest.Y1);
            }
            if (_context.AlphaScale != 1)
            {
                int factor = (int)MathF.Floor(Math.Clamp(_context.AlphaScale, 0, 1) * 65536 + 0.5f);
                uint scaled = 0;
                for (int component = 0; component < 4; component++)
                    scaled |= (uint)(((byte)(sample >> (component * 8)) * factor + 32768) >> 16) << (component * 8);
                sample = scaled;
            }
            if (_context.Effects is { } effects) sample = effects.Apply(sample, x + (int)i, y);
            if (_context.GlyphAlpha is { } glyph)
            {
                if (!_floating && CompositingMode == MilCompositingMode.SourceOver && coverage == 64)
                {
                    uint background = MemoryMarshal.Read<uint>(destination.AsSpan(offset, 4));
                    uint blended = _useClearType
                        ? glyph.ApplyClearTypeOver(x + (int)i, y, sample, background)
                        : glyph.ApplyGrayscaleOver(x + (int)i, y, sample, background);
                    if (WritingOpaqueBgr) blended |= 0xff000000u;
                    MemoryMarshal.Write(destination.AsSpan(offset, 4), in blended);
                    continue;
                }
                sample = glyph.ApplyGrayscale(x + (int)i, y, sample);
            }
            if (_floating)
            {
                uint covered = 0;
                for (int component = 0; component < 4; component++)
                    covered |= (uint)(((byte)(sample >> (component * 8)) * coverage + 32) >> 6) << (component * 8);
                var value = PbgraToFloat(covered);
                var span = destination.AsSpan(offset, 16);
                if (CompositingMode == MilCompositingMode.SourceOver)
                    value += MemoryMarshal.Read<System.Numerics.Vector4>(span) * (1 - value.W);
                MemoryMarshal.Write(span, in value);
                continue;
            }
            BlendBytePixel(destination, offset, sample, coverage);
        }
    }

    private uint ReadAffinePixel(int x, int y)
    {
        if ((uint)x >= _sourceWidth || (uint)y >= _sourceHeight)
            return Direct3D9SoftwareRenderTargetSurface.ConvertToSrgb(_context.BorderColor, true);
        uint value = MemoryMarshal.Read<uint>(_affinePixels.AsSpan(checked(((int)_sourceWidth * y + x) * 4), 4));
        return _opaque ? value | 0xff000000 : value;
    }
}
