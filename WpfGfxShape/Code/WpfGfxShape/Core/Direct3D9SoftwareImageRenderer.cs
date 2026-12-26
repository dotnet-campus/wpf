using System.Runtime.InteropServices;
using WpfGfxShape.Abi;

namespace WpfGfxShape.Core;

internal sealed unsafe partial class Direct3D9SoftwareImageRenderer : IDisposable
{
    private readonly byte* _destination;
    private readonly uint _destinationStride;
    private readonly uint _destinationSize;
    private readonly uint _width;
    private readonly uint _height;
    private readonly Direct3D9SoftwareRenderTargetSurface _surface;
    private byte[] _pixels = [];
    private readonly bool _floating;
    private readonly bool _bgr24;
    private readonly byte[]? _bgr24Scan;
    private bool WritingOpaqueBgr => _bgr24 && _layers.Count == 0;
    private int BytesPerPixel => _floating ? 16 : 4;
    internal Direct3D9SurfaceRect TargetBounds => new(0, 0, checked((int)_width), checked((int)_height));
    private SoftwareImageDrawingContext _context;
    private uint ScalingMode => _context.BitmapScalingMode;
    private MilCompositingMode CompositingMode => _context.CompositingMode;
    private readonly Stack<(byte[] Pixels, double Opacity, SoftwareImageCoverage? Mask, float? AlphaMask, GeneratedImageMask? ImageMask, Direct3D9SurfaceRect Bounds)> _layers = new();

    internal int BeginOpacityLayer(double opacity, SoftwareImageCoverage? mask = null, float? alphaMask = null, GeneratedImageMask? imageMask = null)
    {
        if (_drawKind != DrawKind.None) return Direct3D9Factory.WgxInvalidCallHResult;
        if (!double.IsFinite(opacity) || opacity < 0 || opacity > 1) return Direct3D9Factory.InvalidArgumentHResult;
        var parent = _layers.TryPeek(out var active) ? active.Bounds : TargetBounds;
        var requested = imageMask?.LayerBounds ?? parent;
        int left = Math.Clamp(requested.Left, parent.Left, parent.Right);
        int top = Math.Clamp(requested.Top, parent.Top, parent.Bottom);
        int right = Math.Clamp(requested.Right, left, parent.Right);
        int bottom = Math.Clamp(requested.Bottom, top, parent.Bottom);
        var bounds = new Direct3D9SurfaceRect(left, top, right, bottom);
        _layers.Push((new byte[checked((right - left) * (bottom - top) * BytesPerPixel)], opacity, mask, alphaMask, imageMask, bounds));
        return 0;
    }

    internal int EndOpacityLayer()
    {
        if (_drawKind != DrawKind.None || _layers.Count == 0) return Direct3D9Factory.WgxInvalidCallHResult;
        var layer = _layers.Pop();
        nint effectList = 0;
        int result = MilEffectList.Create(out effectList);
        if (result < 0) return result;
        SoftwareBitmapEffects? effects = null;
        try
        {
            if (layer.ImageMask is { } imageMask)
            {
                result = AddImageMask(effectList, imageMask, false, out _, out _);
                if (result < 0) return result;
            }
            if (layer.AlphaMask is { } alpha)
            {
                result = AddSolidMask(effectList, alpha);
                if (result < 0) return result;
            }
            result = MilEffectList.AddAlphaScale(effectList, (float)layer.Opacity);
            if (result < 0) return result;
            result = SoftwareBitmapEffects.Capture(effectList, out effects);
            if (result < 0) return result;
        }
        finally
        {
            Direct3D9Factory.Release(effectList);
            if (result < 0) effects?.Dispose();
        }
        using var ownedEffects = effects;
        if (effects is null) return Direct3D9Factory.UnexpectedHResult;
        var bounds = layer.Bounds;
        int left = Math.Clamp(bounds.Left, 0, checked((int)_width));
        int top = Math.Clamp(bounds.Top, 0, checked((int)_height));
        int right = Math.Clamp(bounds.Right, left, checked((int)_width));
        int bottom = Math.Clamp(bounds.Bottom, top, checked((int)_height));
        if (right == left || bottom == top) return 0;
        uint layerWidth = (uint)(right - left), layerHeight = (uint)(bottom - top);
        nint bitmap = 0, bitmapLock = 0;
        try
        {
            Guid format = _floating ? new("6fddc324-4e03-4bfe-b185-3d77768dc91a") : new("6fddc324-4e03-4bfe-b185-3d77768dc910");
            result = SoftwareBitmap.Create(layerWidth, layerHeight, 96, 96, format, out bitmap);
            if (result < 0) return result;
            result = ((delegate* unmanaged[Stdcall]<nint, nint, uint, nint*, int>)(*(void***)bitmap)[8])(bitmap, 0, 2, &bitmapLock);
            if (result < 0) return result;
            uint size, stride; byte* pixels;
            result = ((delegate* unmanaged[Stdcall]<nint, uint*, byte**, int>)(*(void***)bitmapLock)[5])(bitmapLock, &size, &pixels);
            if (result < 0) return result;
            result = ((delegate* unmanaged[Stdcall]<nint, uint*, int>)(*(void***)bitmapLock)[4])(bitmapLock, &stride);
            if (result < 0) return result;
            int rowBytes = checked((int)layerWidth * BytesPerPixel);
            ulong required = (ulong)(layerHeight - 1) * stride + (uint)rowBytes;
            if (pixels == null || stride < rowBytes || required > size) return Direct3D9Factory.InvalidArgumentHResult;
            for (uint y = 0; y < layerHeight; y++)
                layer.Pixels.AsSpan(checked((int)y * rowBytes), rowBytes)
                    .CopyTo(new Span<byte>(pixels + (nuint)y * stride, rowBytes));
            Direct3D9Factory.Release(bitmapLock); bitmapLock = 0;
            // Native DrawLayer composites its materialized bitmap through the drawing pipeline.
            return DrawTransformed(bitmap, new(0, 0, layerWidth, layerHeight),
                new(new(1, 1, left, top), new(left, top, right, bottom), 3, MilCompositingMode.SourceOver,
                    Antialias: layer.Mask is not null, PrefilterEnabled: false, Effects: effects, GeometryMask: layer.Mask,
                    EffectToDevice: GeneratedImageTransform.Identity), false);
        }
        finally { Direct3D9Factory.Release(bitmapLock); Direct3D9Factory.Release(bitmap); }
    }
    private byte[] _sourceRow = [];
    private byte[] _nextRow = [];
    private int _drawWidth;
    private int _drawHeight;
    private long _uIncrement;
    private long _vIncrement;
    private long _uOrigin;
    private long _vOrigin;
    private int _yFraction;
    private nint _source;
    private uint _sourceWidth;
    private uint _sourceHeight;
    private int _x;
    private int _y;
    private bool _opaque;
    private enum DrawKind { None, Affine, Gradient }

    private DrawKind _drawKind;
    private Direct3D9SurfaceRect _drawClip;

    internal Direct3D9SoftwareImageRenderer(Direct3D9SoftwareRenderTargetSurface surface)
    {
        _surface = surface;
        _width = surface.State.Width;
        _height = surface.State.Height;
        _floating = surface.State.PixelFormat == MilPixelFormat.Prgba128BppFloat;
        _bgr24 = surface.State.PixelFormat == MilPixelFormat.Bgr24Bpp;
        if (_bgr24) _bgr24Scan = GC.AllocateUninitializedArray<byte>(checked((int)_width * 4));
    }

    internal Direct3D9SoftwareImageRenderer(byte* destination, uint size, uint stride, uint width, uint height,
        bool floating = false, bool bgr24 = false, byte[]? bgr24Scan = null)
    {
        _floating = floating;
        _bgr24 = bgr24;
        _bgr24Scan = bgr24Scan;
        _destination = destination;
        _destinationStride = stride;
        _destinationSize = size;
        _width = width;
        _height = height;
        _surface = new(width, height,
            pixelFormat: floating ? MilPixelFormat.Prgba128BppFloat : MilPixelFormat.Pbgra32Bpp,
            imageRenderer: this);
    }

    internal int Draw(nint source, MilRectD rectangle, double offsetX, double offsetY, bool isMilSource, bool prefiltered = false)
    {
        bool opaque, needsConversion;
        int hr;
        if (isMilSource)
        {
            MilPixelFormat format;
            hr = ((delegate* unmanaged[Stdcall]<nint, MilPixelFormat*, int>)(*(void***)source)[4])(source, &format);
            if (hr < 0) return hr;
            opaque = format == MilPixelFormat.Bgr32Bpp;
            needsConversion = !opaque && format != MilPixelFormat.Pbgra32Bpp;
        }
        else
        {
            hr = GetWicSourceFormat(source, out Guid format);
            if (hr < 0) return hr;
            opaque = format == new Guid("6fddc324-4e03-4bfe-b185-3d77768dc90e");
            needsConversion = !opaque && format != new Guid("6fddc324-4e03-4bfe-b185-3d77768dc910");
        }
        uint width, height;
        hr = ((delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)(*(void***)source)[3])(source, &width, &height);
        if (hr < 0) return hr;
        double x = rectangle.X + offsetX, y = rectangle.Y + offsetY;
        // Fractional bounds still require coverage rasterization.
        if (!double.IsFinite(x) || !double.IsFinite(y) || x != Math.Truncate(x) || y != Math.Truncate(y)
            || x < int.MinValue || x > int.MaxValue || y < int.MinValue || y > int.MaxValue
            || !double.IsFinite(rectangle.Width) || !double.IsFinite(rectangle.Height)
            || rectangle.Width != Math.Truncate(rectangle.Width) || rectangle.Height != Math.Truncate(rectangle.Height)
            || rectangle.Width <= 0 || rectangle.Height <= 0
            || rectangle.Width > int.MaxValue || rectangle.Height > int.MaxValue
            || width == 0 || height == 0 || width > int.MaxValue / 4 || height > int.MaxValue)
            return Direct3D9Factory.NotImplementedHResult;
        if (!prefiltered && (_context.PrefilterEnabled ?? (ScalingMode is not (1 or 3))))
        {
            uint filteredWidth = PrefilterSize(width, (float)rectangle.Width / width);
            uint filteredHeight = PrefilterSize(height, (float)rectangle.Height / height);
            if (filteredWidth != width || filteredHeight != height)
            {
                RecordSoftwareCacheInstallation(source);
                return DrawPrefiltered(source, rectangle, offsetX, offsetY, isMilSource, filteredWidth, filteredHeight);
            }
        }
        _drawWidth = (int)rectangle.Width;
        _drawHeight = (int)rectangle.Height;
        float scaleX = (float)width / _drawWidth, scaleY = (float)height / _drawHeight;
        _uIncrement = (long)MathF.Round(scaleX * 65536);
        _vIncrement = (long)MathF.Round(scaleY * 65536);
        _uOrigin = (long)MathF.Round((scaleX * 0.5f - 0.5f) * 65536);
        _vOrigin = (long)MathF.Round((scaleY * 0.5f - 0.5f) * 65536);
        if (needsConversion)
        {
            RecordSoftwareCacheInstallation(source);
            return DrawConverted(source, rectangle, offsetX, offsetY, isMilSource, prefiltered);
        }
        _opaque = opaque;
        _source = source;
        _sourceWidth = width;
        _sourceHeight = height;
        _x = (int)x; _y = (int)y;
        _sourceRow = new byte[checked((int)width * 4)];
        _nextRow = new byte[_sourceRow.Length];
        try { return FillBitmapPath(); }
        finally { _source = 0; _sourceRow = []; _nextRow = []; }
    }

    private static int GetWicSourceFormat(nint source, out Guid format)
    {
        Guid value;
        int result = ((delegate* unmanaged[Stdcall]<nint, Guid*, int>)(*(void***)source)[4])(source, &value);
        format = result >= 0 ? value : default;
        return result;
    }

    private void RecordSoftwareCacheInstallation(nint source)
    {
        if (_drawClip.Right <= _drawClip.Left || _drawClip.Bottom <= _drawClip.Top) return;

        Guid id = new("c46d6fde-0e59-4cfd-89b1-c935906dfbd9");
        nint bitmap = 0;
        var query = (delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(void***)source)[0];
        if (query(source, &id, &bitmap) < 0 || bitmap == 0) return;
        try
        {
            if (SoftwareBitmap.IsOwnMilBitmap(bitmap)) SoftwareBitmap.GetDirtyHistory(bitmap).InstallSoftwareSlot();
            else if (WicBitmapAdapter.IsOwnMilBitmap(bitmap)) WicBitmapAdapter.GetDirtyHistory(bitmap).InstallSoftwareSlot();
        }
        finally { Direct3D9Factory.Release(bitmap); }
    }

    private uint PrefilterSize(uint original, float scale)
        => ComputePrefilterSize(original, scale, _context.PrefilterThreshold ?? MathF.Sqrt(2));

    internal static uint ComputePrefilterSize(uint original, float scale, float shrinkThreshold)
    {
        if (shrinkThreshold <= 0) return original;
        float threshold = 1 / shrinkThreshold;
        if (scale > threshold) return original;
        if (scale * original <= 1) return 1;
        float exponent = MathF.Log(scale) / MathF.Log(threshold);
        float desired = threshold >= 1 || !float.IsFinite(exponent) || exponent >= original
            ? original * scale
            : original * (float)Math.Pow(threshold, (int)MathF.Floor(exponent));
        return Math.Clamp((uint)MathF.Ceiling(desired), 1u, original);
    }

    private int DrawPrefiltered(nint source, MilRectD rectangle, double offsetX, double offsetY, bool isMilSource, uint width, uint height)
    {
        nint wicSource = 0, scaler = 0;
        try
        {
            nint input = source;
            if (isMilSource)
            {
                int query = MilBitmapSourceAdapter.Create(source, out wicSource);
                if (query < 0) return query;
                if (wicSource == 0) return Direct3D9Factory.NoInterfaceHResult;
                input = wicSource;
            }
            int result = BitmapFormatConverter.CreateScaler(input, width, height, out scaler);
            if (result < 0) return result;
            return Draw(scaler, rectangle, offsetX, offsetY, false, prefiltered: true);
        }
        finally { Direct3D9Factory.Release(scaler); Direct3D9Factory.Release(wicSource); }
    }

    private int DrawConverted(nint source, MilRectD rectangle, double offsetX, double offsetY, bool isMilSource, bool prefiltered)
    {
        nint wicSource = 0, converter = 0;
        try
        {
            nint input = source;
            if (isMilSource)
            {
                int query = MilBitmapSourceAdapter.Create(source, out wicSource);
                if (query < 0) return query;
                if (wicSource == 0) return Direct3D9Factory.NoInterfaceHResult;
                input = wicSource;
            }
            int result = BitmapFormatConverter.Create(input, new("6fddc324-4e03-4bfe-b185-3d77768dc910"), out converter);
            if (result < 0) return result;
            return Draw(converter, rectangle, offsetX, offsetY, false, prefiltered);
        }
        finally
        {
            Direct3D9Factory.Release(converter);
            Direct3D9Factory.Release(wicSource);
        }
    }

    internal int Lock(out byte[] pixels, out int stride, out Direct3D9SurfaceRect bounds, out bool usesScanlineBuffer)
    {
        pixels = [];
        bounds = TargetBounds;
        usesScanlineBuffer = false;
        stride = checked((int)_width * BytesPerPixel);
        if (_layers.TryPeek(out var layer))
        {
            bounds = layer.Bounds;
            stride = checked((bounds.Right - bounds.Left) * BytesPerPixel);
            pixels = _pixels = layer.Pixels;
            return 0;
        }
        int rowBytes = _bgr24 ? checked((int)_width * 3) : stride;
        ulong required = _height == 0 ? 0 : (ulong)(_height - 1) * _destinationStride + (uint)rowBytes;
        if (_destination == null || _destinationStride < rowBytes || required > _destinationSize)
            return Direct3D9Factory.InvalidArgumentHResult;
        if (_bgr24)
        {
            pixels = _bgr24Scan ?? GC.AllocateUninitializedArray<byte>(stride);
            usesScanlineBuffer = true;
            return 0;
        }
        _pixels = new byte[checked(stride * (int)_height)];
        for (uint y = 0; y < _height; y++)
            new ReadOnlySpan<byte>(_destination + (nuint)y * _destinationStride, stride)
                .CopyTo(_pixels.AsSpan(checked((int)y * stride), stride));
        pixels = _pixels;
        return 0;
    }

    internal int ClearBgr24(MilColorF color, Direct3D9SurfaceRect clip)
    {
        uint pixel = Direct3D9SoftwareScanPipeline.PremultiplyArgb32(
            Direct3D9SoftwareRenderTargetSurface.ConvertToSrgb(color, false));
        for (int y = clip.Top; y < clip.Bottom; y++)
        {
            Direct3D9SoftwareScanPipeline.CopyPbgra32ConstantToBgr24(
                _destination + (nuint)y * _destinationStride + (nuint)clip.Left * 3, clip.Right - clip.Left, pixel);
        }
        return Direct3D9Factory.SuccessHResult;
    }

    internal void Unlock()
    {
        if (_pixels.Length == 0) return;
        if (_layers.Count != 0)
        {
            _pixels = [];
            return;
        }
        int stride = checked((int)_width * BytesPerPixel);
        for (uint y = 0; y < _height; y++)
            _pixels.AsSpan(checked((int)y * stride), stride)
                .CopyTo(new Span<byte>(_destination + (nuint)y * _destinationStride, stride));
        _pixels = [];
    }

    private int PrepareLocked(Direct3D9SurfaceRect clip)
    {
        if (_layers.TryPeek(out var layer))
            clip = new(Math.Max(clip.Left, layer.Bounds.Left), Math.Max(clip.Top, layer.Bounds.Top),
                Math.Min(clip.Right, layer.Bounds.Right), Math.Min(clip.Bottom, layer.Bounds.Bottom));
        _drawClip = clip;
        if (clip.Right <= clip.Left || clip.Bottom <= clip.Top) return 0;
        return _context.Effects?.Prepare(_context, _floating) ?? 0;
    }

    private int FillBitmapPath() => DrawLocked(_drawClip);

    private int DrawLocked(Direct3D9SurfaceRect clip)
    {
        if (_coverage is not null) return DrawAffineLocked(clip);
        int left = (int)Math.Max(clip.Left, (long)_x);
        int right = (int)Math.Min(clip.Right, (long)_x + _drawWidth);
        int top = (int)Math.Max(clip.Top, (long)_y);
        int bottom = (int)Math.Min(clip.Bottom, (long)_y + _drawHeight);
        if (left >= right || top >= bottom) return 0;
        int hr = _surface.SetupPipeline(this);
        if (hr < 0) return hr;
        fixed (byte* row = _sourceRow)
        fixed (byte* nextRow = _nextRow)
        {
            for (int y = top; y < bottom; y++)
            {
                long v = _vOrigin + ((long)y - _y) * _vIncrement;
                var selection = Direct3D9SoftwareBilinearSpan.Select64BitFallbackTexels(0, v, _sourceWidth, _sourceHeight, MilBitmapWrapMode.Extend);
                _yFraction = selection.YFraction;
                Direct3D9BitmapSourceRectangle region = new(0, selection.Y1, (int)_sourceWidth, 1);
                hr = Direct3D9BitmapSource.CopyPixels(_source, region, _sourceWidth * 4, _sourceWidth * 4, (nint)row);
                if (hr < 0) return hr;
                if (selection.Y1 == selection.Y2) _sourceRow.CopyTo(_nextRow, 0);
                else
                {
                    region = new(0, selection.Y2, (int)_sourceWidth, 1);
                    hr = Direct3D9BitmapSource.CopyPixels(_source, region, _sourceWidth * 4, _sourceWidth * 4, (nint)nextRow);
                    if (hr < 0) return hr;
                }
                _surface.OutputSpan(y, left, right);
            }
        }
        return 0;
    }

    internal void RunScan(byte[] destination, int offset, uint count, int x, int y)
    {
        if (!WritingOpaqueBgr)
        {
            BlendSpan(destination, offset, count, x, y);
            return;
        }

        if (_destination == null)
        {
            fixed (byte* pixels = destination)
                BlendBgr24Span(pixels + offset, _bgr24Scan!, 0, count, x, y);
        }
        else
        {
            BlendBgr24Span(_destination + (nuint)y * _destinationStride + (nuint)x * 3, destination, offset, count, x, y);
        }
    }

    private void BlendBgr24Span(byte* start, byte[] destination, int offset, uint count, int x, int y)
    {
        byte* pixel = start;
        int end = checked(offset + (int)count * 4);
        for (int i = offset; i < end; i += 4, pixel += 3)
        {
            destination[i] = pixel[0];
            destination[i + 1] = pixel[1];
            destination[i + 2] = pixel[2];
            destination[i + 3] = 255;
        }

        BlendSpan(destination, offset, count, x, y);

        pixel = start;
        for (int i = offset; i < end; i += 4, pixel += 3)
        {
            if (pixel[0] == destination[i] && pixel[1] == destination[i + 1] && pixel[2] == destination[i + 2])
                continue;
            pixel[0] = destination[i];
            pixel[1] = destination[i + 1];
            pixel[2] = destination[i + 2];
        }
    }

    private void BlendSpan(byte[] destination, int offset, uint count, int x, int y)
    {
        _context.Effects?.GenerateSpan(x, y, count);
        if (_context.Gradient is { } gradient) { BlendGradientSpan(gradient, destination, offset, count, x, y); return; }
        if (_floating && _context.WorkingFormat == SoftwareImageWorkingFormat.Native)
        { BlendFloatSpan(destination, offset, count, x, y); return; }
        if (_coverage is not null) { BlendAffineSpan(destination, offset, count, x, y); return; }
        long u = _uOrigin + ((long)x - _x) * _uIncrement;
        for (uint pixel = 0; pixel < count; pixel++, u += _uIncrement, offset += 4)
        {
            var selection = Direct3D9SoftwareBilinearSpan.Select64BitFallbackTexels(u, 0, _sourceWidth, _sourceHeight, MilBitmapWrapMode.Extend);
            uint sample = Direct3D9SoftwareBilinearSpan.InterpolateBilinearArgb(
                ReadPixel(_sourceRow, selection.X1), ReadPixel(_sourceRow, selection.X2),
                ReadPixel(_nextRow, selection.X1), ReadPixel(_nextRow, selection.X2), selection.XFraction, _yFraction);
            if (_context.Effects is { } effects) sample = effects.Apply(sample, x + (int)pixel, y);
            BlendBytePixel(destination, offset, sample);
        }
    }

    private void BlendBytePixel(byte[] destination, int offset, uint sample, int coverage = 64)
    {
        bool copy = CompositingMode == MilCompositingMode.SourceCopy;
        if (WritingOpaqueBgr)
        {
            if (coverage != 64)
            {
                uint covered = 0;
                for (int channel = 0; channel < 4; channel++)
                    covered |= (uint)(((byte)(sample >> (channel * 8)) * coverage + 32) >> 6) << (channel * 8);
                sample = covered;
            }
            if (!copy && sample >> 24 == 0) return;
            var pixel = destination.AsSpan(offset, 4);
            uint result = copy ? Direct3D9SoftwareScanPipeline.CopyPbgra32ToOpaqueBgr(sample)
                : Direct3D9SoftwareScanPipeline.BlendPbgra32OverOpaqueBgr(sample, MemoryMarshal.Read<uint>(pixel));
            MemoryMarshal.Write(pixel, in result);
            return;
        }

        int alpha = ((byte)(sample >> 24) * coverage + 32) >> 6;
        for (int channel = 0; channel < 4; channel++)
        {
            int value = ((byte)(sample >> (channel * 8)) * coverage + 32) >> 6;
            destination[offset + channel] = copy ? (byte)value
                : (byte)Math.Min(255, value + (destination[offset + channel] * (255 - alpha) + 127) / 255);
        }
    }

    private uint ReadPixel(byte[] row, int x)
    {
        uint value = MemoryMarshal.Read<uint>(row.AsSpan(checked(x * 4), 4));
        return _opaque ? value | 0xff000000 : value;
    }

    internal void AbortOpacityLayers()
    {
        // Discard innermost buffers first, without applying masks or invoking source callbacks.
        while (_layers.TryPop(out _)) { }
    }

    public void Dispose()
    {
        // An aborted frame must not composite unfinished layers.
        AbortOpacityLayers();
        _surface.Dispose();
        _pixels = [];
    }
}
