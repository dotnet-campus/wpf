using System.Numerics;
using System.Runtime.InteropServices;

namespace WpfGfxShape.Core;

internal sealed class Direct3D9SoftwarePixelBuffer(byte[] pixels, int stride)
{
    internal bool IsLocked { get; private set; }

    internal byte[] Pixels => pixels;
    internal int Stride => stride;

    internal int Lock()
    {
        if (IsLocked)
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        IsLocked = true;
        return Direct3D9Factory.SuccessHResult;
    }

    internal void Unlock() => IsLocked = false;
}

internal delegate int Direct3D9CreateSoftware3DSurface(
    out Direct3D9Software3DSurface? software3DSurface);

internal readonly record struct Direct3D9SoftwareRenderTargetBinding(
    uint Width,
    uint Height,
    MilPixelFormat PixelFormat,
    double DpiX,
    double DpiY);

internal readonly record struct Direct3D9SoftwareRenderTargetState(
    uint Width,
    uint Height,
    MilPixelFormat PixelFormat,
    MilPixelFormat ColorDataPixelFormat,
    uint BytesPerPixel,
    float DpiX,
    float DpiY);

internal readonly record struct Direct3D9SoftwareRenderTargetBitmapCreationRequest(
    uint Width,
    uint Height,
    MilPixelFormat PixelFormat,
    float DpiX,
    float DpiY,
    uint? AssociatedDisplayIndex,
    Direct3D9RenderTargetInitializationFlags InitializationFlags);

internal sealed class Direct3D9SoftwareRenderTargetSurface : IDisposable
{
    private Direct3D9SoftwareRenderTargetState _state;
    private readonly Direct3D9SoftwareImageRenderer? _imageRenderer;
    private readonly Direct3D9SoftwareGdiPresenter? _gdiPresenter;
    private Matrix3x2 _deviceTransform;
    private Direct3D9SurfaceRect _currentClip;
    private uint _resizeUniqueness = 1;
    private readonly Direct3D9SoftwarePixelBuffer? _buffer;
    private bool _ownsBufferLock;
    private readonly Direct3D9CreateSoftware3DSurface? _createSoftware3DSurface;
    private readonly Direct3D9SoftwareIntermediateBuffers _intermediateBuffers;
    private Direct3D9SoftwareImageRenderer? _bitmapRasterizer;
    private readonly bool _forceClearType;
    private readonly Direct3D9SoftwareScanPipeline _scanPipeline;
    private readonly Direct3D9SoftwareIntermediateRenderTargetCreator _intermediateRenderTargetCreator;
    private Direct3D9Software3DSurface? _software3DSurface;
    private Direct3D9SurfaceRect _lockedBounds;
    private bool _usesScanlineBuffer;
    private byte[]? _targetPixels;
    private int _targetStride;
    private bool _in3D;
    private bool _hasFailedGdiBinding;
    private bool _isDisposed;

    internal Direct3D9SoftwareRenderTargetSurface(
        uint width,
        uint height,
        Direct3D9SoftwarePixelBuffer? buffer = null,
        Direct3D9CreateSoftware3DSurface? createSoftware3DSurface = null,
        MilPixelFormat pixelFormat = MilPixelFormat.Pbgra32Bpp,
        double dpiX = 96.0,
        double dpiY = 96.0,
        bool forceClearType = false,
        uint? associatedDisplayIndex = null,
        Direct3D9DisplaySetManager? displayManager = null,
        Direct3D9SoftwareImageRenderer? imageRenderer = null,
        Direct3D9SoftwareGdiPresenter? gdiPresenter = null)
    {
        if (imageRenderer is null && gdiPresenter is null)
        {
            ArgumentNullException.ThrowIfNull(buffer);
        }

        int result = TryCreateState(
            new Direct3D9SoftwareRenderTargetBinding(width, height, pixelFormat, dpiX, dpiY),
            out _state);
        if (result < 0)
        {
            throw new ArgumentException("The initial software render target state is invalid.", nameof(pixelFormat));
        }

        _deviceTransform = CreateDeviceTransform(_state);
        _imageRenderer = imageRenderer;
        _gdiPresenter = gdiPresenter;
        _buffer = buffer;
        _createSoftware3DSurface = createSoftware3DSurface;
        _intermediateBuffers = new Direct3D9SoftwareIntermediateBuffers();
        _forceClearType = forceClearType;
        _scanPipeline = new Direct3D9SoftwareScanPipeline();
        _intermediateRenderTargetCreator = new Direct3D9SoftwareIntermediateRenderTargetCreator(associatedDisplayIndex, displayManager);
    }

    internal bool In3D => _in3D;

    internal bool HasFailedGdiBinding => _hasFailedGdiBinding;

    internal void InvalidateGdiBinding() => _hasFailedGdiBinding = true;

    internal bool HasSoftware3DSurface => _software3DSurface is not null;

    internal Direct3D9SoftwareRenderTargetState State => _state;

    internal Direct3D9SoftwareIntermediateBuffers IntermediateBuffers => _intermediateBuffers;

    internal uint GetResizeUniqueness()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        return _resizeUniqueness;
    }

    internal Matrix3x2 GetDeviceTransform()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        return _deviceTransform;
    }

    internal Direct3D9SurfaceRect GetCurrentClip()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        return _currentClip;
    }

    internal InternalRenderTargetType GetRenderTargetType()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        return InternalRenderTargetType.SoftwareRaster;
    }

    internal uint GetRealizationCacheIndex()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        return Direct3D9ImmediateBrushRealizer.SoftwareRealizationCacheIndex;
    }

    internal bool HasAlpha()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        return _state.PixelFormat == MilPixelFormat.Pbgra32Bpp;
    }

    internal int CreateRenderTargetBitmap(
        uint width,
        uint height,
        Direct3D9IntermediateRenderTargetUsage usage,
        Direct3D9RenderTargetInitializationFlags initializationFlags,
        out Direct3D9SoftwareRenderTargetBitmap? renderTargetBitmap)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        return _intermediateRenderTargetCreator.CreateRenderTargetBitmap(
            _state,
            width,
            height,
            usage,
            initializationFlags,
            out renderTargetBitmap);
    }

    internal int ReadEnabledDisplays(Span<bool> enabledDisplays)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        return _intermediateRenderTargetCreator.ReadEnabledDisplays(enabledDisplays);
    }

    internal int SetupPipeline(Direct3D9SoftwareImageRenderer renderer) =>
        _scanPipeline.InitializeForRendering(_state.PixelFormat, renderer);

    internal void OutputSpan(int y, int xMin, int xMax)
    {
        var bounds = _lockedBounds;
        System.Diagnostics.Debug.Assert(_targetPixels is not null && y >= bounds.Top && y < bounds.Bottom);
        System.Diagnostics.Debug.Assert(xMin >= bounds.Left && xMax > xMin && xMax <= bounds.Right);
        int row = _usesScanlineBuffer ? 0 : y - bounds.Top;
        int offset = row * _targetStride + (xMin - bounds.Left) * (int)_state.BytesPerPixel;
        _scanPipeline.Run(_targetPixels, offset, (uint)(xMax - xMin), xMin, y);
    }

    internal int Resize(uint width, uint height)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (_in3D)
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        _bitmapRasterizer = null;
        _state = _state with { Width = width, Height = height };
        _software3DSurface?.Resize(width, height);
        return Direct3D9Factory.SuccessHResult;
    }

    internal int SetSurface(Direct3D9SoftwareRenderTargetBinding binding)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (_in3D)
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        Cleanup(releaseSoftware3DSurface: false);
        UpdateResizeUniqueness();

        int result = TryCreateState(binding, out Direct3D9SoftwareRenderTargetState state);

        if (result >= 0)
        {
            result = _intermediateBuffers.AllocateBuffers(state.Width);
        }

        if (result >= 0 && _software3DSurface is not null)
        {
            _software3DSurface.Resize(state.Width, state.Height);
            result = Direct3D9Factory.SuccessHResult;
        }

        if (result < 0)
        {
            if (_gdiPresenter is not null)
            {
                InvalidateGdiBinding();
            }

            Cleanup(releaseSoftware3DSurface: true);
            return result;
        }

        _hasFailedGdiBinding = false;
        _bitmapRasterizer = null;
        _state = state;
        _deviceTransform = CreateDeviceTransform(state);
        return result;
    }

    internal int Clear(MilColorF? color, Direct3D9SurfaceRect? aliasedClip = null)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (_in3D)
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        if (!color.HasValue)
        {
            UnlockTarget();
            return Direct3D9Factory.SuccessHResult;
        }

        int result = LockTarget(out byte[] targetPixels, out int targetStride);
        if (result >= 0)
        {
            result = ValidateLockedTarget(targetPixels, targetStride, _state);
        }

        if (result >= 0)
        {
            try
            {
                Direct3D9SurfaceRect surfaceBounds = new(0, 0, checked((int) _state.Width), checked((int) _state.Height));
                if (TryIntersect(surfaceBounds, aliasedClip ?? surfaceBounds, out Direct3D9SurfaceRect requested) &&
                    TryIntersect(requested, _lockedBounds, out Direct3D9SurfaceRect clip))
                {
                    result = ClearLockedSurface(targetPixels, targetStride, color.GetValueOrDefault(), clip);
                }
            }
            catch (OverflowException)
            {
                result = Direct3D9Factory.InvalidArgumentHResult;
            }
        }

        UnlockTarget();
        return result;
    }

    internal int DrawBitmap(nint source, MilRectD rectangle, SoftwareImageDrawingContext context,
        bool isMilSource = true, Direct3D9SoftwareImageRenderer.AffineSampling? sampling = null,
        int outputX = 0, int outputY = 0)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (_in3D) return Direct3D9Factory.WgxInvalidCallHResult;

        try
        {
            var bounds = context.AliasedClip ?? new Direct3D9SurfaceRect(0, 0, checked((int)_state.Width), checked((int)_state.Height));
            if (!UpdateCurrentClip(bounds, out var clip)) return Direct3D9Factory.SuccessHResult;

            int result = LockTarget(out byte[] pixels, out int stride);
            if (result < 0) return result;
            result = ValidateLockedTarget(pixels, stride, _state);
            if (result < 0) return result;
            SetLockedTarget(pixels, stride);

            var renderer = _imageRenderer ?? (_bitmapRasterizer ??= new Direct3D9SoftwareImageRenderer(this));
            return NormalizeNoRenderResult(renderer.DrawBitmapLocked(source, rectangle, context, clip,
                isMilSource, sampling, outputX, outputY));
        }
        catch (OverflowException)
        {
            return Direct3D9Factory.InvalidArgumentHResult;
        }
        finally
        {
            ReleaseExpensiveResourcesCore();
            UnlockTarget();
        }
    }

    internal int DrawInfinitePath(SoftwareImageDrawingContext context, GradientTexture fill) =>
        DrawPath(context, null, fill);

    internal int DrawPath(SoftwareImageDrawingContext context, SoftwareImageCoverage? coverage, GradientTexture? fill,
        int outputX = 0, int outputY = 0,
        (SoftwareStrokeContours.Figure[] Figures, GeneratedPenResource Pen, GradientTexture Brush)? stroke = null)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (_in3D)
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        int result = Direct3D9Factory.SuccessHResult;
        try
        {
            Direct3D9SurfaceRect bounds = new(0, 0, checked((int)_state.Width), checked((int)_state.Height));
            if (!UpdateCurrentClip(context.AliasedClip ?? bounds, out var clip)) return result;
            result = LockTarget(out byte[] pixels, out int stride);
            if (result >= 0) result = ValidateLockedTarget(pixels, stride, _state);
            if (result < 0) return NormalizeNoRenderResult(result);
            SetLockedTarget(pixels, stride);

            var renderer = _imageRenderer ?? (_bitmapRasterizer ??= new Direct3D9SoftwareImageRenderer(this));
            if (fill is not null)
            {
                result = renderer.DrawGradientLocked(fill, coverage, context, clip, outputX, outputY);
            }

            if (result >= 0 && stroke is { } outline)
            {
                ReleaseExpensiveResourcesCore();
                if (!SoftwareStrokeWidening.TryCreate(outline.Figures, outline.Pen, context.WorldToDevice, out var widened, out _, clip: bounds))
                    result = Direct3D9Factory.BadNumberHResult;
                else
                    result = renderer.DrawGradientLocked(outline.Brush, widened, context, clip, outputX, outputY);
            }
        }
        catch (OverflowException)
        {
            result = Direct3D9Factory.InvalidArgumentHResult;
        }
        finally
        {
            ReleaseExpensiveResourcesCore();
            UnlockTarget();
        }

        return NormalizeNoRenderResult(result);
    }

    internal int DrawGlyphs(Direct3D9SurfaceRect aliasedClip, nint brushRealizer,
        nint brushContext, nint contextState, nint intermediateCreator, GeneratedGlyphAlpha glyph)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (_in3D)
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        int result = Direct3D9Factory.SuccessHResult;
        try
        {
            if (!UpdateCurrentClip(aliasedClip, out Direct3D9SurfaceRect clip))
            {
                return result;
            }

            result = Abi.NativeBrushRealizerReader.RealizeBrush(brushRealizer, _intermediateRenderTargetCreator.AssociatedDisplayId,
                brushContext, contextState, intermediateCreator, out nint brush);
            if (result < 0)
            {
                return NormalizeNoRenderResult(result);
            }

            if (brush == 0) return result;
            var bounds = glyph.TextureBounds;
            if (!TryIntersect(clip, bounds, out var glyphClip)) return result;

            result = LockTarget(out byte[] targetPixels, out int targetStride);
            if (result >= 0)
            {
                result = ValidateLockedTarget(targetPixels, targetStride, _state);
            }

            if (result >= 0)
            {
                SetLockedTarget(targetPixels, targetStride);
                var renderer = _imageRenderer ?? (_bitmapRasterizer ??= new Direct3D9SoftwareImageRenderer(this));
                result = renderer.DrawGlyphsLocked(brush, glyph, glyphClip, _forceClearType || !HasAlpha());
            }
        }
        catch (OverflowException)
        {
            result = Direct3D9Factory.InvalidArgumentHResult;
        }
        finally
        {
            ReleaseExpensiveResourcesCore();
            UnlockTarget();
        }

        return NormalizeNoRenderResult(result);
    }

    internal int GetNumQueuedPresents(out uint queuedPresentCount)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        queuedPresentCount = 0;
        return Direct3D9Factory.SuccessHResult;
    }

    internal unsafe int DrawVideo(SoftwareImageDrawingContext context, nint surfaceRenderer, nint bitmapSource, MilRectD rectangle)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        bool endRender = false;
        nint currentBitmapSource = 0;
        int result;
        try
        {
            if (surfaceRenderer != 0)
            {
                var begin = (delegate* unmanaged[Stdcall]<nint, nint, nint*, int>)(*(void***)surfaceRenderer)[4];
                result = begin(surfaceRenderer, 0, &currentBitmapSource);
                if (result < 0)
                {
                    return result;
                }

                endRender = true;
            }
            else
            {
                currentBitmapSource = bitmapSource;
                if (currentBitmapSource != 0)
                {
                    Direct3D9Factory.AddRef(currentBitmapSource);
                }
            }

            if (currentBitmapSource == 0)
            {
                return Direct3D9Factory.SuccessHResult;
            }

            return DrawBitmap(currentBitmapSource, rectangle, context with { PrefilterEnabled = false });
        }
        finally
        {
            if (endRender)
            {
                _ = ((delegate* unmanaged[Stdcall]<nint, int>)(*(void***)surfaceRenderer)[5])(surfaceRenderer);
            }

            Direct3D9Factory.Release(currentBitmapSource);
        }
    }

    internal int Begin3D(Direct3D9SurfaceRect bounds, bool useZBuffer, float z)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (_in3D)
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        int result = LockTarget(out byte[] targetPixels, out int targetStride);
        if (result >= 0)
        {
            result = ValidateLockedTarget(targetPixels, targetStride, _state);
        }

        if (result < 0)
        {
            UnlockTarget();
            Cleanup3DResources();
            return result;
        }

        _targetPixels = targetPixels;
        _targetStride = targetStride;

        if (_software3DSurface is null)
        {
            result = TryCreateSoftware3DSurface();
            if (result < 0)
            {
                UnlockTarget();
                if (IsUnavailableSoftwareRasterizer(result))
                {
                    _in3D = true;
                    return Direct3D9Factory.SuccessHResult;
                }

                return result;
            }
        }

        Direct3D9SurfaceRect surfaceBounds = IntersectWithTarget(bounds);
        result = _software3DSurface!.BeginSw3D(
            targetPixels,
            targetStride,
            surfaceBounds,
            useZBuffer,
            z);
        if (result < 0)
        {
            UnlockTarget();
        }
        else
        {
            _in3D = true;
        }

        Cleanup3DResources();
        return result;
    }

    internal int DrawMesh3D(Func<int> drawMesh3D, bool draw3DDisabled = false)
    {
        ArgumentNullException.ThrowIfNull(drawMesh3D);
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (!_in3D)
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        int result = draw3DDisabled || _software3DSurface is null
            ? Direct3D9Factory.SuccessHResult
            : _software3DSurface.DrawMesh3D(drawMesh3D);
        Cleanup3DResources();
        return result;
    }

    internal int End3D()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (!_in3D)
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        int result = Direct3D9Factory.SuccessHResult;
        try
        {
            if (_software3DSurface is not null)
            {
                if (_targetPixels is null)
                {
                    result = Direct3D9Factory.WgxInvalidCallHResult;
                }
                else
                {
                    result = _software3DSurface.EndSw3D(_targetPixels, _targetStride);
                }
            }
        }
        finally
        {
            _in3D = false;
            UnlockTarget();
            Cleanup3DResources();
        }

        return result;
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        _scanPipeline.ReleaseExpensiveResources();
        _bitmapRasterizer = null;
        _intermediateRenderTargetCreator.Dispose();
        if (_in3D || _targetPixels is not null)
        {
            _in3D = false;
            UnlockTarget();
        }

        Cleanup(releaseSoftware3DSurface: true);
        _intermediateBuffers.Dispose();
    }

    private void Cleanup(bool releaseSoftware3DSurface)
    {
        _intermediateBuffers.FreeBuffers();
        if (releaseSoftware3DSurface)
        {
            ReleaseSoftware3DSurface();
        }
    }

    private int LockTarget(out byte[] targetPixels, out int targetStride)
    {
        targetPixels = null!;
        targetStride = 0;

        if (_imageRenderer is not null)
        {
            return _imageRenderer.Lock(out targetPixels, out targetStride, out _lockedBounds, out _usesScanlineBuffer);
        }

        _lockedBounds = new Direct3D9SurfaceRect(0, 0, (int)_state.Width, (int)_state.Height);
        _usesScanlineBuffer = false;
        if (_gdiPresenter is not null)
        {
            return _hasFailedGdiBinding
                ? Direct3D9Factory.WgxInvalidCallHResult
                : _gdiPresenter.Lock(out targetPixels, out targetStride);
        }

        int result = _buffer!.Lock();
        if (result >= 0)
        {
            _ownsBufferLock = true;
            targetStride = _buffer.Stride;
            targetPixels = _buffer.Pixels;
        }

        return result;
    }

    private void SetLockedTarget(byte[] targetPixels, int targetStride)
    {
        _targetPixels = targetPixels;
        _targetStride = targetStride;
    }

    private void ReleaseExpensiveResourcesCore()
    {
        _scanPipeline.ReleaseExpensiveResources();
    }

    private void UnlockTarget()
    {
        _targetPixels = null;
        _targetStride = 0;
        _lockedBounds = default;
        _usesScanlineBuffer = false;
        if (_imageRenderer is not null)
        {
            _imageRenderer.Unlock();
        }
        else if (_gdiPresenter is not null)
        {
            _gdiPresenter.Unlock();
        }
        else if (_buffer is not null && _ownsBufferLock)
        {
            _ownsBufferLock = false;
            _buffer.Unlock();
        }
    }

    private int TryCreateSoftware3DSurface()
    {
        if (_createSoftware3DSurface is null)
        {
            return _imageRenderer is not null
                ? Direct3D9Factory.NotImplementedHResult
                : Direct3D9Factory.NotAvailableHResult;
        }

        Direct3D9Software3DSurface? candidate = null;
        try
        {
            int result = _createSoftware3DSurface(out candidate);
            if (result < 0)
            {
                return result;
            }

            _software3DSurface = candidate;
            candidate = null;
            return result;
        }
        catch (COMException exception)
        {
            return exception.HResult;
        }
        catch (OutOfMemoryException)
        {
            return Direct3D9Factory.OutOfMemoryHResult;
        }
        finally
        {
            candidate?.Dispose();
        }
    }

    private void Cleanup3DResources()
    {
        _software3DSurface?.CleanupFreedResources();
    }

    private void ReleaseSoftware3DSurface()
    {
        Direct3D9Software3DSurface? software3DSurface = _software3DSurface;
        _software3DSurface = null;
        software3DSurface?.Dispose();
    }

    private int ClearLockedSurface(
        byte[] targetPixels,
        int targetStride,
        MilColorF color,
        Direct3D9SurfaceRect clip)
    {
        if (_usesScanlineBuffer)
        {
            return _imageRenderer!.ClearBgr24(color, clip);
        }

        int width = clip.Right - clip.Left;
        int offset = checked((clip.Top - _lockedBounds.Top) * targetStride +
            (clip.Left - _lockedBounds.Left) * (int)_state.BytesPerPixel);
        if (_state.PixelFormat == MilPixelFormat.Bgr24Bpp)
        {
            uint pixel = Direct3D9SoftwareScanPipeline.PremultiplyArgb32(ConvertToSrgb(color, false));
            for (int y = clip.Top; y < clip.Bottom; y++, offset += targetStride)
            {
                Direct3D9SoftwareScanPipeline.CopyPbgra32ConstantToBgr24(targetPixels.AsSpan(offset, width * 3), pixel);
            }
        }
        else if (_state.PixelFormat is MilPixelFormat.Pbgra32Bpp or MilPixelFormat.Bgra32Bpp or MilPixelFormat.Bgr32Bpp)
        {
            uint argb = ConvertToSrgb(color, _state.PixelFormat == MilPixelFormat.Pbgra32Bpp);
            for (int y = clip.Top; y < clip.Bottom; y++, offset += targetStride)
            {
                MemoryMarshal.Cast<byte, uint>(targetPixels.AsSpan(offset, width * 4)).Fill(argb);
            }
        }
        else
        {
            return Direct3D9Factory.GenericFailureHResult;
        }

        return Direct3D9Factory.SuccessHResult;
    }

    private Direct3D9SurfaceRect IntersectWithTarget(Direct3D9SurfaceRect bounds)
    {
        return new Direct3D9SurfaceRect(
            Math.Max(0, bounds.Left),
            Math.Max(0, bounds.Top),
            Math.Min(checked((int) _state.Width), bounds.Right),
            Math.Min(checked((int) _state.Height), bounds.Bottom));
    }

    private bool UpdateCurrentClip(
        Direct3D9SurfaceRect aliasedClip,
        out Direct3D9SurfaceRect currentClip)
    {
        Direct3D9SurfaceRect surfaceBounds = new(
            0,
            0,
            checked((int) _state.Width),
            checked((int) _state.Height));
        if (TryIntersect(surfaceBounds, aliasedClip, out currentClip))
        {
            _currentClip = currentClip;
            return true;
        }

        _currentClip = default;
        return false;
    }

    private static bool TryIntersect(
        Direct3D9SurfaceRect first,
        Direct3D9SurfaceRect second,
        out Direct3D9SurfaceRect intersection)
    {
        int left = Math.Max(first.Left, second.Left);
        int top = Math.Max(first.Top, second.Top);
        int right = Math.Min(first.Right, second.Right);
        int bottom = Math.Min(first.Bottom, second.Bottom);
        if (right > left && bottom > top)
        {
            intersection = new Direct3D9SurfaceRect(left, top, right, bottom);
            return true;
        }

        intersection = default;
        return false;
    }

    private static int NormalizeNoRenderResult(int result)
    {
        return result is Direct3D9Factory.NonInvertibleMatrixHResult or Direct3D9Factory.BadNumberHResult
            ? Direct3D9Factory.SuccessHResult
            : result;
    }

    internal static uint ConvertToSrgb(MilColorF color, bool premultiply)
    {
        byte alpha = RoundToByte(color.Alpha);
        byte red = ConvertScRgbChannelToSrgbByte(color.Red);
        byte green = ConvertScRgbChannelToSrgbByte(color.Green);
        byte blue = ConvertScRgbChannelToSrgbByte(color.Blue);
        if (premultiply)
        {
            float clampedAlpha = Math.Clamp(color.Alpha, 0f, 1f);
            red = RoundByteValue(red * clampedAlpha);
            green = RoundByteValue(green * clampedAlpha);
            blue = RoundByteValue(blue * clampedAlpha);
        }

        return (uint) (alpha << 24 | red << 16 | green << 8 | blue);
    }

    private static byte ConvertScRgbChannelToSrgbByte(float value)
    {
        if (!(value > 0f))
        {
            return 0;
        }

        if (value >= 1f)
        {
            return byte.MaxValue;
        }

        const float lookupScale = 3354f;
        float lookupValue = MathF.Floor((lookupScale * value) + 0.5f) / lookupScale;
        float srgb = lookupValue <= 0.0031308f
            ? lookupValue * 12.92f
            : (1.055f * MathF.Pow(lookupValue, 1f / 2.4f)) - 0.055f;
        return RoundToByte(srgb);
    }

    private static byte RoundToByte(float value) => RoundByteValue(Math.Clamp(value, 0f, 1f) * byte.MaxValue);

    private static byte RoundByteValue(float value) => (byte) Math.Clamp(MathF.Floor(value + 0.5f), 0f, byte.MaxValue);

    private static int TryCreateState(
        Direct3D9SoftwareRenderTargetBinding binding,
        out Direct3D9SoftwareRenderTargetState state)
    {
        state = default;
        int result = GetColorDataPixelFormat(binding.PixelFormat, out MilPixelFormat colorDataPixelFormat);
        if (result < 0)
        {
            return result;
        }

        float dpiX = (float) binding.DpiX;
        float dpiY = (float) binding.DpiY;
        if (!(binding.DpiX > 0) ||
            !(binding.DpiY > 0) ||
            !double.IsFinite(binding.DpiX) ||
            !double.IsFinite(binding.DpiY) ||
            !float.IsFinite(dpiX) ||
            !float.IsFinite(dpiY))
        {
            return Direct3D9Factory.InvalidArgumentHResult;
        }

        byte bitsPerPixel = MilPixelFormatInfo.GetBitsPerPixel(binding.PixelFormat);
        if (bitsPerPixel <= 8 || binding.PixelFormat is
            MilPixelFormat.Indexed1Bpp or
            MilPixelFormat.Indexed2Bpp or
            MilPixelFormat.Indexed4Bpp or
            MilPixelFormat.Indexed8Bpp)
        {
            return Direct3D9Factory.InvalidArgumentHResult;
        }

        state = new Direct3D9SoftwareRenderTargetState(
            binding.Width,
            binding.Height,
            binding.PixelFormat,
            colorDataPixelFormat,
            (uint) bitsPerPixel >> 3,
            dpiX,
            dpiY);
        return Direct3D9Factory.SuccessHResult;
    }

    private static Matrix3x2 CreateDeviceTransform(Direct3D9SoftwareRenderTargetState state) =>
        Matrix3x2.CreateScale(state.DpiX, state.DpiY);

    private void UpdateResizeUniqueness()
    {
        _resizeUniqueness++;
        if (_resizeUniqueness == 0)
        {
            _resizeUniqueness++;
        }
    }

    private static int GetColorDataPixelFormat(
        MilPixelFormat pixelFormat,
        out MilPixelFormat colorDataPixelFormat)
    {
        if (pixelFormat is
            MilPixelFormat.Bgr32Bpp101010 or
            MilPixelFormat.Rgb48BppFixedPoint or
            MilPixelFormat.Bgr96BppFixedPoint or
            MilPixelFormat.Rgb128BppFloat or
            MilPixelFormat.Rgba128BppFloat or
            MilPixelFormat.Prgba128BppFloat or
            MilPixelFormat.Gray16BppFixedPoint or
            MilPixelFormat.Gray32BppFloat)
        {
            colorDataPixelFormat = MilPixelFormat.Prgba128BppFloat;
            return Direct3D9Factory.SuccessHResult;
        }

        if (pixelFormat is >= MilPixelFormat.Indexed1Bpp and <= MilPixelFormat.Prgba64Bpp)
        {
            colorDataPixelFormat = MilPixelFormat.Pbgra32Bpp;
            return Direct3D9Factory.SuccessHResult;
        }

        colorDataPixelFormat = MilPixelFormat.Undefined;
        return Direct3D9Factory.WinCodecInternalErrorHResult;
    }

    private int ValidateLockedTarget(
        byte[] targetPixels,
        int targetStride,
        Direct3D9SoftwareRenderTargetState state)
    {
        if (targetPixels is null)
        {
            return Direct3D9Factory.UnexpectedHResult;
        }

        try
        {
            var bounds = _lockedBounds;
            int rowBytes = checked((bounds.Right - bounds.Left) * (int)state.BytesPerPixel);
            int height = checked(bounds.Bottom - bounds.Top);
            if (_usesScanlineBuffer) height = Math.Min(height, 1);
            int requiredSize = height == 0
                ? 0
                : checked((height - 1) * targetStride + rowBytes);
            if (targetStride < rowBytes || targetPixels.Length < requiredSize)
            {
                return Direct3D9Factory.InvalidArgumentHResult;
            }
        }
        catch (OverflowException)
        {
            return Direct3D9Factory.InvalidArgumentHResult;
        }

        return Direct3D9Factory.SuccessHResult;
    }

    private static bool IsUnavailableSoftwareRasterizer(int result)
    {
        return result is Direct3D9Factory.NotAvailableHResult or Direct3D9Factory.NotFoundHResult;
    }
}
