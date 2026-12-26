namespace WpfGfxShape.Core;

internal sealed class Direct3D9SoftwareIntermediateRenderTargetCreator : IDisposable
{
    private const uint MaxIntToFloat = 1u << 24;

    private readonly uint? _associatedDisplayId;
    internal uint AssociatedDisplayId => _associatedDisplayId ?? uint.MaxValue;
    private readonly Direct3D9DisplaySetManager? _displayManager;
    private bool _isDisposed;

    internal Direct3D9SoftwareIntermediateRenderTargetCreator(
        uint? associatedDisplayId,
        Direct3D9DisplaySetManager? displayManager = null)
    {
        _associatedDisplayId = associatedDisplayId;
        _displayManager = displayManager;
    }

    internal int CreateRenderTargetBitmap(
        in Direct3D9SoftwareRenderTargetState state,
        uint width,
        uint height,
        Direct3D9IntermediateRenderTargetUsage usage,
        Direct3D9RenderTargetInitializationFlags initializationFlags,
        out Direct3D9SoftwareRenderTargetBitmap? renderTargetBitmap)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        renderTargetBitmap = null;

        if (width > MaxIntToFloat || height > MaxIntToFloat)
        {
            return Direct3D9Factory.UnsupportedTextureSizeHResult;
        }

        MilPixelFormat pixelFormat = (usage.Flags & Direct3D9IntermediateRenderTargetUsageFlags.ForBlending) != 0
            ? state.ColorDataPixelFormat
            : state.PixelFormat;

        Direct3D9SoftwareRenderTargetBitmapCreationRequest request = new(
            width,
            height,
            pixelFormat,
            96f,
            96f,
            _associatedDisplayId,
            initializationFlags);

        int result = Abi.SoftwareBitmap.CreateMilBitmap(width, height, request.DpiX, request.DpiY, pixelFormat, out nint internalSurface);
        if (result < 0)
        {
            return result;
        }

        try
        {
            renderTargetBitmap = new Direct3D9SoftwareRenderTargetBitmap(internalSurface, request);
            return Direct3D9Factory.SuccessHResult;
        }
        catch (OutOfMemoryException)
        {
            return Direct3D9Factory.OutOfMemoryHResult;
        }
        finally
        {
            Direct3D9Factory.Release(internalSurface);
        }
    }

    internal int ReadEnabledDisplays(Span<bool> enabledDisplays)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        Direct3D9DisplaySet? displaySet = _displayManager?.GetCurrentDisplaySet();
        if (displaySet is null)
        {
            return Direct3D9Factory.NotInitializedHResult;
        }

        uint index = uint.MaxValue;
        if (_associatedDisplayId is uint id)
        {
            int result = displaySet.GetDisplayIndexFromDisplayId(id, out index);
            if (result < 0)
            {
                return result;
            }
        }

        for (int i = 0; i < enabledDisplays.Length; i++)
        {
            enabledDisplays[i] = i == index;
        }
        return Direct3D9Factory.SuccessHResult;
    }

    public void Dispose()
    {
        _isDisposed = true;
    }
}
