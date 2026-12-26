namespace WpfGfxShape.Core;

internal sealed class Direct3D9SoftwareRenderTargetBitmap : IDisposable
{
    private nint _internalSurface;

    internal Direct3D9SoftwareRenderTargetBitmapCreationRequest CreationRequest { get; }

    internal Direct3D9SoftwareRenderTargetBitmap(
        nint internalSurface,
        Direct3D9SoftwareRenderTargetBitmapCreationRequest creationRequest = default)
    {
        if (internalSurface == 0)
        {
            throw new ArgumentException("The internal surface must not be null.", nameof(internalSurface));
        }

        CreationRequest = creationRequest;
        Direct3D9Factory.AddRef(internalSurface);
        _internalSurface = internalSurface;
    }

    internal int GetBitmapSource(out nint bitmapSource)
    {
        ObjectDisposedException.ThrowIf(_internalSurface == 0, this);

        bitmapSource = _internalSurface;
        Direct3D9Factory.AddRef(bitmapSource);
        return Direct3D9Factory.SuccessHResult;
    }

    internal int GetCacheableBitmapSource(out nint bitmapSource)
    {
        return GetBitmapSource(out bitmapSource);
    }

    internal int GetBitmap(out nint bitmap)
    {
        ObjectDisposedException.ThrowIf(_internalSurface == 0, this);

        bitmap = _internalSurface;
        Direct3D9Factory.AddRef(bitmap);
        return Direct3D9Factory.SuccessHResult;
    }

    public void Dispose()
    {
        nint internalSurface = _internalSurface;
        if (internalSurface == 0)
        {
            return;
        }

        _internalSurface = 0;
        Direct3D9Factory.Release(internalSurface);
    }
}
