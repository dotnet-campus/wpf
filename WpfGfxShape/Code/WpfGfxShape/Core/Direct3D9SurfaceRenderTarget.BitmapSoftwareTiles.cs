using Silk.NET.Direct3D9;

namespace WpfGfxShape.Core;

internal sealed unsafe partial class Direct3D9SurfaceRenderTarget
{
    internal int DrawHighQualityBitmapSoftwareTiles(nint bitmap, MilRectD rectangle,
        GeneratedImageTransform transform, Direct3D9SurfaceRect? clip)
    {
        Direct3D9SoftwareImageRenderer.AffineSampling? sampling = null;
        return DrawSoftwareTiles(transform.Apply(rectangle), clip, (tiles, tile, localClip) =>
        {
            sampling ??= new(transform);
            var context = new SoftwareImageDrawingContext(new GeneratedImageTransform(1, 1, -tile.X, -tile.Y).Prepend(transform),
                localClip, (uint)MilBitmapScalingMode.HighQuality, MilCompositingMode.SourceCopy, Antialias: false,
                PrefilterEnabled: true);
            return tiles.Draw(bitmap, rectangle, context, tile, sampling);
        }, () => sampling?.Dispose());
    }

    internal int DrawGradientSoftwareTiles(GradientTexture gradient, SoftwareImageCoverage coverage,
        MilRectD bounds, GeneratedImageTransform transform, Direct3D9SurfaceRect clip)
    {
        return DrawSoftwareTiles(bounds, clip, (tiles, tile, localClip) =>
        {
            var context = new SoftwareImageDrawingContext(transform, localClip, 0, MilCompositingMode.SourceCopy);
            return tiles.DrawGradient(gradient, coverage, context, tile);
        });
    }

    private int DrawSoftwareTiles(MilRectD bounds, Direct3D9SurfaceRect? clip,
        Func<Direct3D9BitmapSoftwareTiles, Direct3D9PointAndSizeRect, Direct3D9SurfaceRect, int> drawTile,
        Action? releaseSampling = null)
    {
        if (!double.IsFinite(bounds.X) || !double.IsFinite(bounds.Y)
            || !double.IsFinite(bounds.X + bounds.Width) || !double.IsFinite(bounds.Y + bounds.Height))
            return Direct3D9Factory.InvalidArgumentHResult;
        if (bounds.Width <= 0 || bounds.Height <= 0) return 0;

        int result = _device.GetBitmapSoftwareTiles(out var tiles);
        if (result < 0) return result;
        if (tiles is null) return Direct3D9Factory.InternalErrorHResult;
        if (Abi.PartitionManagerExports.IsPrimitiveSoftwareFallbackDisabled) return 0;

        // The tile grid starts at the inflated shape bounds intersected with the target, not the draw clip.
        int left = (int)Math.Clamp(Math.Floor(bounds.X - 1), 0, _width);
        int top = (int)Math.Clamp(Math.Floor(bounds.Y - 1), 0, _height);
        int right = (int)Math.Clamp(Math.Ceiling(bounds.X + bounds.Width + 1), 0, _width);
        int bottom = (int)Math.Clamp(Math.Ceiling(bounds.Y + bounds.Height + 1), 0, _height);
        var effective = GetEffectiveBitmapClip(clip ?? _bounds);
        if (left >= right || top >= bottom || effective.Left >= effective.Right || effective.Top >= effective.Bottom) return 0;

        bool ownsScene = !_device.IsInScene;
        if (ownsScene)
        {
            result = _device.BeginScene();
            if (result < 0) return result;
        }
        try
        {
            try { result = DrawTiles(); }
            finally { releaseSampling?.Invoke(); }
        }
        finally
        {
            if (ownsScene)
            {
                int end = _device.EndScene();
                if (result >= 0) result = end;
            }
        }
        return result;

        int DrawTiles()
        {
            for (int y = top; y < bottom;)
            {
                int height = Math.Min(tiles.Height, bottom - y);
                for (int x = left; x < right;)
                {
                    int width = Math.Min(tiles.Width, right - x);
                    var tile = new Direct3D9PointAndSizeRect(x, y, width, height);
                    if (TryIntersect(new(x, y, x + width, y + height), effective, out var visible))
                    {
                        var localClip = new Direct3D9SurfaceRect(visible.Left - x, visible.Top - y, visible.Right - x, visible.Bottom - y);
                        int hr = drawTile(tiles, tile, localClip);
                        if (hr < 0) return hr;
                    }
                    x += width;
                }
                y += height;
            }
            return 0;
        }
    }
}

internal sealed unsafe class Direct3D9BitmapSoftwareTiles : Direct3D9Resource
{
    private readonly Direct3D9Texture[] _textures;
    private readonly Direct3D9LockableTexturePair[] _pairs;
    private int _current;

    private Direct3D9BitmapSoftwareTiles(Direct3D9Device device, Direct3D9Texture[] textures,
        Direct3D9LockableTexturePair[] pairs) : base(device.ResourceManager)
    {
        _textures = textures;
        _pairs = pairs;
    }

    internal int Width => (int)_textures[0].Width;
    internal int Height => (int)_textures[0].Height;

    internal static int TryCreate(Direct3D9Device device, out Direct3D9BitmapSoftwareTiles? tiles)
    {
        tiles = null;
        var description = new SurfaceDesc { Format = Format.A8R8G8B8, Type = Resourcetype.Texture,
            Pool = device.ManagedPool, Width = 128, Height = 128 };
        int result = device.GetMinimalTextureDescription(ref description, true, Direct3D9MinimalTextureDescriptionFlags.CheckAll);
        if (result < 0) return result;
        if (description.Format != Format.A8R8G8B8 || description.Width == 0 || description.Height == 0)
            return Direct3D9Factory.InternalErrorHResult;

        Direct3D9Texture? first = null, second = null;
        try
        {
            result = device.TryCreateLockableTexture(description.Width, description.Height, 0, description.Format, description.Pool, out first);
            if (result < 0) return result;
            result = device.TryCreateLockableTexture(description.Width, description.Height, 0, description.Format, description.Pool, out second);
            if (result < 0) return result;
            if (first is null || second is null) return Direct3D9Factory.InternalErrorHResult;
            tiles = new(device, [first, second], [new(first), new(second)]);
            first = second = null;
            return 0;
        }
        catch (OutOfMemoryException) { return Direct3D9Factory.OutOfMemoryHResult; }
        finally
        {
            second?.Dispose();
            first?.Dispose();
        }
    }

    internal int Draw(nint bitmap, MilRectD rectangle, SoftwareImageDrawingContext context, Direct3D9PointAndSizeRect tile,
        Direct3D9SoftwareImageRenderer.AffineSampling sampling)
    {
        return DrawTile(tile, renderer => renderer.DrawTransformed(bitmap, rectangle, context,
            isMilSource: true, sampling, tile.X, tile.Y), requireUnlockSuccess: false);
    }

    internal int DrawGradient(GradientTexture gradient, SoftwareImageCoverage coverage, SoftwareImageDrawingContext context,
        Direct3D9PointAndSizeRect tile)
    {
        return DrawTile(tile, renderer => renderer.DrawGradient(gradient, coverage, context, tile.X, tile.Y),
            requireUnlockSuccess: true);
    }

    private int DrawTile(Direct3D9PointAndSizeRect tile, Func<Direct3D9SoftwareImageRenderer, int> rasterize, bool requireUnlockSuccess)
    {
        var pair = _pairs[_current];
        using var tileLock = pair.CreateLock();
        int result = tileLock.Lock((uint)tile.Width, (uint)tile.Height, out var data, releaseOnDirtyFailure: true);
        if (result < 0) return result;
        try
        {
            uint pitch = (uint)data.Pitch;
            uint size = checked((uint)(tile.Height - 1) * pitch + (uint)tile.Width * 4);
            using var renderer = new Direct3D9SoftwareImageRenderer(data.MainBits, size, pitch, (uint)tile.Width, (uint)tile.Height);
            result = rasterize(renderer);
        }
        catch (OutOfMemoryException) { result = Direct3D9Factory.OutOfMemoryHResult; }
        finally
        {
            int unlock = tileLock.Unlock();
            if (requireUnlockSuccess && result >= 0 && unlock < 0) result = unlock;
        }
        if (result < 0) return result;
        result = pair.Draw(Device, tile, useAuxiliary: false);
        if (result >= 0) _current ^= 1;
        return result;
    }

    protected override void ReleaseD3DResources()
    {
        foreach (var texture in _textures) texture.Dispose();
    }
}
