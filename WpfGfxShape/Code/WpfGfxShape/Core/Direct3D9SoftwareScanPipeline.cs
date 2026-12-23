namespace WpfGfxShape.Core;

internal readonly record struct Direct3D9SoftwareRenderingPipelineRequest(
    MilPixelFormat TargetPixelFormat,
    nint ColorSource,
    bool PerPrimitiveAntiAliasing,
    bool ComplementAlpha,
    MilCompositingMode CompositingMode,
    uint ClipWidth,
    nint EffectList,
    nint EffectToDevice,
    nint ContextState);

internal readonly record struct Direct3D9SoftwareTextPipelineRequest(
    MilPixelFormat TargetPixelFormat,
    nint ColorSource,
    MilCompositingMode CompositingMode,
    nint GlyphPainter,
    bool NeedsAntiAliasing);

internal delegate void Direct3D9RunSoftwareScanPipeline(
    byte[] destination,
    int destinationOffset,
    uint pixelCount,
    int x,
    int y);

internal sealed record Direct3D9SoftwareScanPipelineCallbacks(
    Func<Direct3D9SoftwareRenderingPipelineRequest, int> InitializeForRendering,
    Func<Direct3D9SoftwareTextPipelineRequest, int> InitializeForTextRendering,
    Direct3D9RunSoftwareScanPipeline Run,
    Action<object?> SetAntialiasedFiller,
    Action ReleaseExpensiveResources);

internal sealed class Direct3D9SoftwareScanPipeline : IDisposable
{
    private readonly Direct3D9SoftwareScanPipelineCallbacks? _callbacks;
    private readonly Direct3D9SoftwareImageRenderer? _imageRenderer;
    private bool _isActive;
    private uint _initializationGeneration;
    private uint _activeGeneration;
    private bool _isBuilding;
    private bool _hasAntialiasedFillerSlot;
    private bool _isDisposed;

    internal Direct3D9SoftwareScanPipeline(
        Direct3D9SoftwareScanPipelineCallbacks? callbacks = null,
        Direct3D9SoftwareImageRenderer? imageRenderer = null)
    {
        _callbacks = callbacks;
        _imageRenderer = imageRenderer;
    }

    internal int InitializeForRendering(Direct3D9SoftwareRenderingPipelineRequest request)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (!TryBeginInitialization())
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        int result = _callbacks?.InitializeForRendering(request) ?? Direct3D9Factory.SuccessHResult;
        return CompleteInitialization(result, request.PerPrimitiveAntiAliasing);
    }

    internal int InitializeForTextRendering(Direct3D9SoftwareTextPipelineRequest request)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (!TryBeginInitialization())
        {
            return Direct3D9Factory.WgxInvalidCallHResult;
        }

        int result = _imageRenderer is not null
            ? Direct3D9Factory.NotImplementedHResult
            : _callbacks?.InitializeForTextRendering(request) ?? Direct3D9Factory.SuccessHResult;
        return CompleteInitialization(result, request.NeedsAntiAliasing);
    }

    internal void Run(byte[] destination, int destinationOffset, uint pixelCount, int x, int y)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (!_isActive || _activeGeneration != _initializationGeneration)
        {
            throw new InvalidOperationException("The software scan pipeline has not been initialized.");
        }

        if (_imageRenderer is not null)
        {
            _imageRenderer.RunScan(destination, destinationOffset, pixelCount, x, y);
        }
        else
        {
            _callbacks?.Run(destination, destinationOffset, pixelCount, x, y);
        }
    }

    internal static uint PremultiplyArgb32(uint pixel)
    {
        uint alpha = pixel >> 24;
        uint blue = ((byte)pixel * alpha + 127) / 255;
        uint green = ((byte)(pixel >> 8) * alpha + 127) / 255;
        uint red = ((byte)(pixel >> 16) * alpha + 127) / 255;
        return (alpha << 24) | (red << 16) | (green << 8) | blue;
    }

    internal static unsafe void CopyPbgra32ConstantToBgr24(byte* destination, int pixelCount, uint pixel)
    {
        pixel = CopyPbgra32ToOpaqueBgr(pixel);
        for (int i = 0; i < pixelCount; i++, destination += 3)
        {
            destination[0] = (byte)pixel;
            destination[1] = (byte)(pixel >> 8);
            destination[2] = (byte)(pixel >> 16);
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

    internal void SetAntialiasedFiller(object? filler)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (_isActive && _hasAntialiasedFillerSlot)
        {
            _callbacks?.SetAntialiasedFiller(filler);
        }
    }

    internal void ReleaseExpensiveResources()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (!_isActive && !_isBuilding)
        {
            return;
        }

        ReleaseExpensiveResourcesCore();
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        if (_isActive || _isBuilding)
        {
            ReleaseExpensiveResourcesCore();
        }

        _isDisposed = true;
    }

    private bool TryBeginInitialization()
    {
        if (_isActive || _isBuilding)
        {
            return false;
        }

        _isBuilding = true;
        _initializationGeneration++;
        return true;
    }

    private int CompleteInitialization(int result, bool hasAntialiasedFillerSlot)
    {
        if (result < 0)
        {
            ReleaseExpensiveResourcesCore();
            return result;
        }

        _isActive = true;
        _activeGeneration = _initializationGeneration;
        _hasAntialiasedFillerSlot = hasAntialiasedFillerSlot;
        _isBuilding = false;
        return result;
    }

    private void ReleaseExpensiveResourcesCore()
    {
        _callbacks?.ReleaseExpensiveResources();
        _isActive = false;
        _activeGeneration = 0;
        _hasAntialiasedFillerSlot = false;
        _isBuilding = false;
    }
}
