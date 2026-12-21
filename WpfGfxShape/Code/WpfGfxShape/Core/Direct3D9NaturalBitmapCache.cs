using System.Numerics;
using Silk.NET.Direct3D9;
using WpfGfxShape.Abi;

namespace WpfGfxShape.Core;

internal sealed unsafe class Direct3D9NaturalBitmapCache : Direct3D9Resource
{
    private static readonly object Sync = new();
    private static readonly Dictionary<nint, List<Direct3D9NaturalBitmapCache>> Entries = [];

    private readonly Direct3D9BitmapRealizationProperties _properties;
    private readonly Direct3D9BitmapColorSourceTextureRealizer _realizer;
    private nint _bitmap;
    internal bool IsRetired => Volatile.Read(ref _bitmap) == 0;

    private Direct3D9NaturalBitmapCache(Direct3D9Device device, nint bitmap, Direct3D9BitmapRealizationProperties properties,
        Direct3D9BitmapColorSourceTextureRealizer realizer) : base(device.ResourceManager)
    {
        _bitmap = bitmap;
        _properties = properties;
        _realizer = realizer;
    }

    internal static bool CanCache(nint bitmap) => bitmap != 0
        && (SoftwareBitmap.IsOwnMilBitmap(bitmap) || WicBitmapAdapter.IsOwnMilBitmap(bitmap));

    internal static Direct3D9PipelineColorSource CreateDrawSource(Direct3D9Device device, nint bitmap,
        Direct3D9BitmapRealizationProperties properties, Matrix3x2 deviceToUv, Action<IDisposable>? ownTemporary = null,
        Func<bool>? allowCacheInstallation = null)
    {
        Direct3D9BitmapColorSourceTextureRealizer? realizer = null;
        var state = new Direct3D9BitmapColorSourceDeviceState(device,
            () => realizer?.RealizedTexture is { IsValid: true } texture ? (IDirect3DBaseTexture9*)texture.Texture : null,
            properties.InterpolationMode, Textureaddress.Clamp, Textureaddress.Clamp,
            useHardwareTransform: false, shaderTextureTransformRegister: null, deviceToUv);
        return state.CreatePipelineColorSource(() =>
        {
            if (device.IsUnusable) return device.UnusableReasonHResult;
            if (realizer is null)
            {
                try { realizer = GetOrInstall(device, bitmap, properties, allowCacheInstallation)?._realizer; }
                catch (OutOfMemoryException) { realizer = null; }
                if (realizer is null)
                {
                    if (ownTemporary is null) return Direct3D9Factory.OutOfMemoryHResult;
                    realizer = CreateRealizer(device, bitmap, properties);
                    ownTemporary(realizer);
                }
            }
            int result = realizer.Realize();
            if (result >= 0 && realizer.RealizedTexture is { IsValid: true } texture) device.Use(texture);
            return result;
        });
    }

    private static Direct3D9BitmapColorSourceTextureRealizer CreateRealizer(Direct3D9Device device, nint bitmap,
        Direct3D9BitmapRealizationProperties properties) => new(() =>
    {
        bool transform = properties.Width != properties.BitmapWidth || properties.Height != properties.BitmapHeight
            || properties.RequiresFormatConversion;
        int result = Direct3D9BitmapColorSourceTextureRealization.TryCreate(device, bitmap, bitmap,
            bitmapSourceIsBitmap: !transform, createAsRenderTarget: false, isEvictable: true, properties,
            isDeviceBitmap: false, new Direct3D9DelayedBounds(), Matrix3x2.Identity, null,
            out var realization, retainReferencedSurface: false, transformSource: transform);
        return (result, realization);
    });

    internal static Direct3D9BitmapRealizationProperties GetContainingProperties(Direct3D9Device device, nint bitmap,
        Direct3D9BitmapRealizationProperties requested)
    {
        if (!requested.OnlyContainsSubRectangleOfSource) return requested;
        lock (Sync)
        {
            if (!Entries.TryGetValue(bitmap, out var entries)) return requested;
            foreach (var entry in entries)
            {
                var cached = entry._properties;
                if (!ReferenceEquals(entry.Device, device) || !SamePartialLayout(cached, requested)
                    || entry._realizer.RealizedTexture is not { IsValid: true }) continue;

                var outer = cached.SourceContained;
                var inner = requested.SourceContained;
                if (outer.Left <= inner.Left && outer.Top <= inner.Top && outer.Right >= inner.Right && outer.Bottom >= inner.Bottom)
                    return cached with { InterpolationMode = requested.InterpolationMode };
            }
        }
        return requested;
    }

    private static bool SamePartialLayout(Direct3D9BitmapRealizationProperties left, Direct3D9BitmapRealizationProperties right) =>
        left.OnlyContainsSubRectangleOfSource && right.OnlyContainsSubRectangleOfSource
        && (left with { SourceContained = right.SourceContained, LayoutU = right.LayoutU, LayoutV = right.LayoutV,
            InterpolationMode = right.InterpolationMode }) == right
        && left.LayoutU.TexelLayout == right.LayoutU.TexelLayout && left.LayoutV.TexelLayout == right.LayoutV.TexelLayout
        && left.LayoutU.TextureAddress == right.LayoutU.TextureAddress && left.LayoutV.TextureAddress == right.LayoutV.TextureAddress;

    private static Direct3D9NaturalBitmapCache? GetOrInstall(Direct3D9Device device, nint bitmap,
        Direct3D9BitmapRealizationProperties properties, Func<bool>? allowCacheInstallation)
    {
        if (allowCacheInstallation?.Invoke() == false) return null;
        // For a natural single-level texture, interpolation affects the draw sampler, not its pixels.
        if (properties.MipMapLevel == Direct3D9TextureMipMapLevel.One
            && properties.LayoutU.TexelLayout == Direct3D9TexelLayout.Natural
            && properties.LayoutV.TexelLayout == Direct3D9TexelLayout.Natural
            && properties.InterpolationMode == MilBitmapInterpolationMode.NearestNeighbor)
            properties = properties with { InterpolationMode = MilBitmapInterpolationMode.Linear };

        lock (Sync)
        {
            if (Entries.TryGetValue(bitmap, out var entries))
            {
                foreach (var entry in entries)
                {
                    if (ReferenceEquals(entry.Device, device) && entry._properties == properties) return entry;
                }
                entries.EnsureCapacity(entries.Count + 1);
            }
            else
            {
                Entries.EnsureCapacity(Entries.Count + 1);
                entries = new(1);
            }

            // The current draw owns the MIL reference. The cache never owns a reference back to its bitmap.
            var realizer = CreateRealizer(device, bitmap, properties);
            var cache = new Direct3D9NaturalBitmapCache(device, bitmap, properties, realizer);
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                var previous = entries[i];
                if (!ReferenceEquals(previous.Device, device) || !SamePartialLayout(previous._properties, properties)) continue;
                var a = previous._properties.SourceContained;
                var b = properties.SourceContained;
                if (a.Left >= b.Right || b.Left >= a.Right || a.Top >= b.Bottom || b.Top >= a.Bottom) continue;
                entries.RemoveAt(i);
                Volatile.Write(ref previous._bitmap, 0);
            }
            entries.Add(cache);
            Entries[bitmap] = entries;
            BitmapDirtyHistory.TryActivateForInstalledCache(bitmap);
            return cache;
        }
    }

    internal static void RetireBitmap(nint bitmap)
    {
        lock (Sync)
        {
            if (!Entries.Remove(bitmap, out var entries)) return;
            foreach (var entry in entries) Volatile.Write(ref entry._bitmap, 0);
        }
    }

    protected override void ReleaseD3DResources()
    {
        lock (Sync)
        {
            nint bitmap = _bitmap;
            Volatile.Write(ref _bitmap, 0);
            if (bitmap != 0 && Entries.TryGetValue(bitmap, out var entries))
            {
                entries.Remove(this);
                if (entries.Count == 0) Entries.Remove(bitmap);
            }
        }
        _realizer.Dispose();
    }
}
