using System.Numerics;
using Silk.NET.Direct3D9;

namespace WpfGfxShape.Core;

internal static class Direct3D9ProductionPipelineBuilder
{
    private static readonly Guid AlphaScale = new("00000520-a8f2-4877-ba0a-fd2b6645fb94");
    private static readonly Guid AlphaMask = new("00000521-a8f2-4877-ba0a-fd2b6645fb94");

    internal static int BuildBitmapEffects(Direct3D9Device device, Direct3D9PipelineColorSource texture,
        MilCompositingMode compositing, nint effects, Direct3D9PathBrushContext context, MilPixelFormat format,
        bool prefilter, out Direct3D9PathPipelineDescription? description)
    {
        description = null;
        using Direct3D9FixedFunctionPipelineItemBuilder builder = new();
        int result = builder.SetTexture(texture);
        if (result < 0) return result;
        result = ProcessEffectList(device, builder, effects, context, format, prefilter);
        if (result < 0) return result;

        var output = Direct3D9VertexFormatAttribute.Xyz | Direct3D9VertexFormatAttribute.Diffuse | builder.GeneratedVertexFormat;
        var input = Direct3D9VertexFormatAttribute.Xy | (Direct3D9VertexFormatAttribute.Diffuse & ~builder.GeneratedVertexFormat);
        var owner = new Direct3D9VertexPipelineOwner(new(device), input, output, Direct3D9VertexFormatAttribute.None);
        var items = builder.DetachItems();
        try
        {
            var pipeline = Direct3D9FixedFunctionPipelineFinalizer.FinalizeBlendOperations(items);
            var state = new Direct3D9ProductionPipelineState(device, texture, compositing, false, bitmapEffects: pipeline);
            description = new(Direct3D9ProductionPipelineInitializer.CreateFixedFunction(items, owner, state), null, true);
            return 0;
        }
        finally
        {
            if (description is null)
            {
                Direct3D9FixedFunctionPipelineItemBuilder.ReleaseOwnedColorSources(items);
                owner.Dispose();
            }
        }
    }

    private static unsafe int ProcessEffectList(Direct3D9Device device, Direct3D9FixedFunctionPipelineItemBuilder builder,
        nint effects, Direct3D9PathBrushContext context, MilPixelFormat format, bool prefilter)
    {
        void** table = *(void***)effects;
        uint count;
        int result = ((delegate* unmanaged[Stdcall]<nint, uint*, int>)table[6])(effects, &count);
        if (result < 0) return result;
        for (uint i = 0; i < count; i++)
        {
            Guid id;
            uint size, resources;
            result = ((delegate* unmanaged[Stdcall]<nint, uint, Guid*, int>)table[7])(effects, i, &id);
            if (result < 0) return result;
            result = ((delegate* unmanaged[Stdcall]<nint, uint, uint*, int>)table[8])(effects, i, &size);
            if (result < 0) return result;
            result = ((delegate* unmanaged[Stdcall]<nint, uint, uint*, int>)table[10])(effects, i, &resources);
            if (result < 0) return result;
            var parameters = (delegate* unmanaged[Stdcall]<nint, uint, uint, void*, int>)table[9];
            if (id == AlphaScale && size == sizeof(float) && resources == 0)
            {
                float scale;
                result = parameters(effects, i, size, &scale);
                if (result < 0) return result;
                result = builder.ProcessAlphaScaleEffect(size, resources, scale);
            }
            else if (id == AlphaMask && size == sizeof(Matrix4x4) && resources == 1)
            {
                Matrix4x4 transform;
                result = parameters(effects, i, size, &transform);
                if (result < 0) return result;
                result = ProcessAlphaMask(device, builder, effects, i, transform, context, format, prefilter);
            }
            else return Direct3D9Factory.UnsupportedOperationHResult;
            if (result < 0) return result;
        }
        return 0;
    }

    private static unsafe int ProcessAlphaMask(Direct3D9Device device, Direct3D9FixedFunctionPipelineItemBuilder builder,
        nint effects, uint index, Matrix4x4 transform, Direct3D9PathBrushContext context, MilPixelFormat format, bool prefilter)
    {
        nint resource = 0, source = 0;
        Direct3D9BitmapColorSourceTextureRealizer? owner = null;
        try
        {
            int result = ((delegate* unmanaged[Stdcall]<nint, uint, uint, nint*, int>)(*(void***)effects)[11])(effects, index, 1, &resource);
            if (result < 0) return result;
            Guid sourceId = new("dd0bf622-0650-4a1e-b20f-4b4ab6edfca3");
            result = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(void***)resource)[0])(resource, &sourceId, &source);
            if (result < 0) return result;

            var m = transform * context.WorldToDevice;
            Matrix3x2 mapping = new(m.M11, m.M12, m.M21, m.M22, m.M41, m.M42);
            var bounds = new Direct3D9DelayedBounds();
            bounds.SetBoundsRectAndInverseTransform(context.SamplingBounds, mapping);
            result = DeriveBitmapSource(device, source, mapping, bounds, format, prefilter, context.CanFallback,
                out owner, out var color);
            if (result < 0) return result;
            result = builder.MultiplyAlphaMask(color!, owner!);
            if (result >= 0) owner = null;
            return result;
        }
        finally
        {
            Direct3D9Factory.Release(resource);
            Direct3D9Factory.Release(source);
            owner?.Dispose();
        }
    }

    internal static unsafe int DeriveBitmapSource(Direct3D9Device device, nint source, Matrix3x2 mapping,
        Direct3D9DelayedBounds bounds, MilPixelFormat format, bool prefilter, bool canFallback,
        out Direct3D9BitmapColorSourceTextureRealizer? owner, out Direct3D9PipelineColorSource? color)
    {
        owner = null;
        color = null;
        void** table = *(void***)source;
        MilPixelFormat input;
        int result = ((delegate* unmanaged[Stdcall]<nint, MilPixelFormat*, int>)table[4])(source, &input);
        if (result < 0) return result;
        result = device.GetSupportedTextureFormat(input, format, false, out var chosen);
        if (result < 0) return canFallback ? Direct3D9Factory.NotImplementedHResult : result;
        uint width, height;
        result = ((delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)table[3])(source, &width, &height);
        if (result < 0) return result;
        uint w = width, h = height;
        if (prefilter)
        {
            w = Direct3D9SoftwareImageRenderer.ComputePrefilterSize(width, new Vector2(mapping.M11, mapping.M12).Length(), MathF.Sqrt(2));
            h = Direct3D9SoftwareImageRenderer.ComputePrefilterSize(height, new Vector2(mapping.M21, mapping.M22).Length(), MathF.Sqrt(2));
        }
        Direct3D9BitmapRealizationProperties properties = new(MilBitmapInterpolationMode.Linear, Direct3D9TextureMipMapLevel.One,
            MilBitmapWrapMode.Extend, chosen, false, width, height, w, h) { RequiresFormatConversion = input != chosen };
        result = Direct3D9BitmapRealizationParameterComputer.ComputeMinimumTextureBounds(device.MaximumTextureWidth,
            device.MaximumTextureHeight, bounds, prefilter, canFallback, ref properties);
        if (result < 0) return result;
        result = Direct3D9BitmapRealizationParameterComputer.InitializeTextureLayoutAndWrapping(MilBitmapWrapMode.Extend,
            device.SupportsTextureCapability((uint)D3D9.PtexturecapsPow2), device.MaximumTextureWidth,
            device.MaximumTextureHeight, canFallback, ref properties);
        if (result < 0) return result;
        result = Direct3D9BitmapColorSourceTransform.Calculate(mapping, properties.LayoutU.Length, properties.LayoutV.Length,
            width, height, properties.Width, properties.Height, properties.SourceContained, properties.LayoutU.TexelLayout,
            properties.LayoutV.TexelLayout, out _);
        if (result < 0) return result;
        owner = new(device, source, properties, bounds, mapping);
        color = owner.CreatePipelineColorSource(device, properties, mapping, false, null);
        return 0;
    }

    internal static int BuildFixedFunction(Direct3D9PipelineColorSource borrowedTexture,
        Direct3D9VertexPipelineOwner vertexOwner, Direct3D9ProductionPipelineState state,
        out Direct3D9ProductionPipelineInitializer? initializer)
    {
        using Direct3D9FixedFunctionPipelineItemBuilder itemBuilder = new(Direct3D9VertexFormatAttribute.None);
        int result = itemBuilder.SetTexture(borrowedTexture);
        if (result < 0)
        {
            initializer = null;
            vertexOwner.Dispose();
            return result;
        }

        IReadOnlyList<Direct3D9FixedFunctionPipelineItem> items = itemBuilder.DetachItems();
        try
        {
            initializer = Direct3D9ProductionPipelineInitializer.CreateFixedFunction(items, vertexOwner, state);
            return Direct3D9Factory.SuccessHResult;
        }
        catch
        {
            Direct3D9FixedFunctionPipelineItemBuilder.ReleaseOwnedColorSources(items);
            vertexOwner.Dispose();
            throw;
        }
    }
}
