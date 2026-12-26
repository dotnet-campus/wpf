using System.Numerics;
using Silk.NET.Direct3D9;
using WpfGfxShape.Abi;

namespace WpfGfxShape.Core;

internal static class GeneratedHardwareGradientGeometry
{
    internal static bool HasGradient(GeneratedRenderDataInstruction instruction)
    {
        var slots = instruction.ResourceSlots;
        int requiredSlots = instruction.Kind switch
        {
            GeneratedRenderDataKind.DrawLine => 1,
            GeneratedRenderDataKind.DrawRectangle or GeneratedRenderDataKind.DrawRoundedRectangle or GeneratedRenderDataKind.DrawEllipse => 2,
            GeneratedRenderDataKind.DrawGeometry or GeneratedRenderDataKind.DrawLineAnimate or GeneratedRenderDataKind.DrawRectangleAnimate => 3,
            GeneratedRenderDataKind.DrawRoundedRectangleAnimate or GeneratedRenderDataKind.DrawEllipseAnimate => 5,
            _ => 0,
        };
        if (requiredSlots == 0 || slots.Count < requiredSlots) return false;
        if (instruction.Kind != GeneratedRenderDataKind.DrawGeometry)
        {
            bool rounded = instruction.Kind is GeneratedRenderDataKind.DrawRoundedRectangle or GeneratedRenderDataKind.DrawRoundedRectangleAnimate;
            if (instruction.Data.Length < (rounded ? 48 : 32)) return false;
        }
        if (instruction.Kind is GeneratedRenderDataKind.DrawLine or GeneratedRenderDataKind.DrawLineAnimate)
            return slots[0] is GeneratedPenResource { HasNonEmptyStroke: true, Brush: GeneratedGradientBrushResource };
        return slots[0] is GeneratedGradientBrushResource
            || slots[1] is GeneratedPenResource { HasNonEmptyStroke: true, Brush: GeneratedGradientBrushResource };
    }

    internal static int Draw(GeneratedRenderDataInstruction instruction, Direct3D9Device device,
        Direct3D9SurfaceRenderTarget target, GeneratedImageTransform transform,
        Direct3D9SurfaceRect? clip, MilCompositingMode compositing)
    {
        if (compositing is not (MilCompositingMode.SourceOver or MilCompositingMode.SourceCopy))
            return Direct3D9Factory.NotImplementedHResult;

        var bounds = target.Bounds;
        if (clip is { } requested)
            bounds = new(Math.Max(bounds.Left, requested.Left), Math.Max(bounds.Top, requested.Top),
                Math.Min(bounds.Right, requested.Right), Math.Min(bounds.Bottom, requested.Bottom));
        if (bounds.Left >= bounds.Right || bounds.Top >= bounds.Bottom) return 0;

        if (instruction.Kind == GeneratedRenderDataKind.DrawGeometry)
            return DrawGeometry(instruction.ResourceSlots[2], instruction.ResourceSlots[0], instruction.ResourceSlots[1]);

        var primitive = GeneratedPrimitiveGeometry.Create(instruction, out var fill, out var pen);
        try { return DrawGeometry(primitive, fill, pen); }
        finally { primitive?.Release(); }

        int DrawGeometry(GeneratedProtocolResource? geometry, GeneratedProtocolResource? fill, GeneratedProtocolResource? pen)
        {
            if (geometry is null) return 0;
            var stroke = pen as GeneratedPenResource;
            var strokeBrush = stroke is { HasNonEmptyStroke: true } ? stroke.Brush : null;
            if (!SupportsBrush(fill) || !SupportsBrush(strokeBrush)) return Direct3D9Factory.NotImplementedHResult;

            var worldToDevice = new Matrix4x4((float)transform.ScaleX, (float)transform.M12, 0, 0,
                (float)transform.M21, (float)transform.ScaleY, 0, 0, 0, 0, 1, 0,
                (float)transform.X, (float)transform.Y, 0, 1);
            PreparedFill? fillPass = null, strokePass = null;
            if (fill is not null)
            {
                if (!GeneratedGeometryBounds.TryGet(geometry, GeneratedImageTransform.Identity, out var localBounds, transform)
                    || !GeneratedGeometryBounds.TryGet(geometry, transform, out var deviceBounds))
                    return Direct3D9Factory.NotImplementedHResult;
                if (localBounds.Width > 0 && localBounds.Height > 0)
                {
                    if (!GeneratedNativeStroke.TryCaptureFill(geometry, transform, out var nativeFill) || nativeFill is null)
                        return Direct3D9Factory.NotImplementedHResult;
                    using var path = new NativeGeneratedPath(nativeFill);
                    int hr = NativeShapeReader.Capture(path.ShapePointer, transform, out var coverage, bounds);
                    if (hr < 0) return hr;
                    fillPass = Prepare(fill, coverage, localBounds, deviceBounds, transform);
                }
            }
            if (strokeBrush is not null && stroke is not null)
            {
                if (!GeneratedNativeStroke.TryCapture(geometry, stroke, transform, out var nativeStroke)
                    || nativeStroke is null || !nativeStroke.TryGetBounds(localSpace: true, out var localBounds))
                    return Direct3D9Factory.NotImplementedHResult;
                using var path = new NativeGeneratedPath(nativeStroke);
                int hr = NativeStrokeReader.Widen(path.ShapePointer, path.PenPointer, worldToDevice,
                    out var coverage, out var deviceBounds, clip: bounds, managedShape: true);
                if (hr < 0) return hr;
                strokePass = Prepare(strokeBrush, coverage, localBounds, deviceBounds, transform);
            }
            if (fillPass is null && strokePass is null) return 0;

            if (!target.CanDrawDisplay()) return 0;
            using Direct3D9DeviceEntryGuard deviceEntry = new(device);
            using Direct3D9UseContextGuard useContext = new(device);
            var state = new Direct3D9ContextState(Matrix4x4.Identity, Matrix4x4.Identity,
                Matrix4x4.Identity, Matrix4x4.Identity, Cull.None, Cmpfunc.Always, false, AliasedClip: bounds);
            int result = target.EnsureState(state);
            if (result >= 0 && result != Direct3D9Factory.ClippedToEmptyHResult)
            {
                if (fillPass is not null) result = Submit(fillPass, device, target, worldToDevice, transform, bounds, compositing);
                if (result >= 0 && strokePass is not null) result = Submit(strokePass, device, target, worldToDevice, transform, bounds, compositing);
            }
            return target.CompleteDisplayDrawing(result);
        }
    }

    private static bool SupportsBrush(GeneratedProtocolResource? brush) =>
        brush is GeneratedGradientBrushResource || GeneratedHardwareRectangle.TryColor(brush, out _);

    private sealed record PreparedFill(SoftwareImageCoverage Coverage, MilRectD DeviceBounds,
        GradientTexture? Texture, uint Color, bool IsGradient);

    private static PreparedFill? Prepare(GeneratedProtocolResource brush, SoftwareImageCoverage? coverage,
        MilRectD localBounds, MilRectD deviceBounds, GeneratedImageTransform transform)
    {
        if (coverage is null) return null;
        if (brush is GeneratedGradientBrushResource gradient)
        {
            // The instruction's frozen brush already contains this frame's opacity-adjusted stops.
            var stops = gradient.RealizedStops;
            if (stops.IsEmpty) return null;
            if (stops.Length == 1)
                return new(coverage, deviceBounds, null, Direct3D9ConstantColorSource.ConvertToPremultipliedSrgb(stops[0].Color), true);
            var texture = GradientTexture.Create(stops, gradient.SnapshotValues,
                gradient is GeneratedRadialGradientBrushResource, localBounds, transform);
            if (texture is { IsRadial: true } && texture.Texels.Length == 1)
                return new(coverage, deviceBounds, null, texture.Texels[0], true);
            return new(coverage, deviceBounds, texture, 0, true);
        }
        GeneratedHardwareRectangle.TryColor(brush, out uint color);
        return new(coverage, deviceBounds, null, color, false);
    }

    private static unsafe int Submit(PreparedFill fill, Direct3D9Device device, Direct3D9SurfaceRenderTarget target,
        Matrix4x4 worldToDevice, GeneratedImageTransform transform, Direct3D9SurfaceRect clip, MilCompositingMode compositing)
    {
        Direct3D9InteropColorSource? upload = null;
        Direct3D9VertexPipelineOwner? owner = null;
        Direct3D9SurfaceRect renderingBounds = default;
        Direct3D9ProductionPipelineState? state = null;
        Direct3D9ProductionVertexDraw? draw = null;
        int cleanupResult = 0;
        var bounds = fill.DeviceBounds;
        var hardwareBounds = new MilRectF((float)bounds.X, (float)bounds.Y,
            (float)(bounds.X + bounds.Width), (float)(bounds.Y + bounds.Height));
        int hr;
        try
        {
            hr = target.ProductionFillPathWithBrush(1, null, hardwareBounds, 1, worldToDevice, 0,
                MilAntiAliasMode.EightByEight, clip,
                static (Direct3D9PathClipperState input, out Direct3D9PathClipperState output) => { output = input; return 0; },
                static (Direct3D9PathClipperState input, nint _, Matrix4x4 _, out Direct3D9PathClipperState output) => { output = input; return 0; },
                static (Direct3D9PathClipperState input, out MilRectF bounds) => { bounds = input.Bounds; return 0; },
                CreateBrush, CreateGeometry, CreateGeometry, compositing);
        }
        finally
        {
            try
            {
                cleanupResult = state?.Unbind() ?? 0;
            }
            finally { upload?.Dispose(); }
        }
        if (hr != Direct3D9Factory.NotImplementedHResult || draw?.SubmissionAttempted == true || !fill.IsGradient)
            return hr < 0 || cleanupResult >= 0 ? hr : cleanupResult;
        if (cleanupResult < 0) return cleanupResult;

        return target.DrawGradientSoftwareTiles(fill.Texture ?? GradientTexture.CreateConstant(fill.Color),
            fill.Coverage, bounds, transform, clip);

        int CreateBrush(nint _, Direct3D9PathBrushContext context, out Direct3D9PathHardwareBrush? brush)
        {
            brush = null;
            renderingBounds = context.RenderingBounds;
            Direct3D9PipelineColorSource? textureSource = null;
            Direct3D9CachedPixelShader? radialShader = null;
            if (fill.Texture is { } gradient)
            {
                var texels = gradient.Texels;
                int result;
                if (gradient.IsRadial)
                {
                    var descriptor = gradient.IsFocal ? Direct3D9ShaderDescriptors.RadialGradientFocal
                        : Direct3D9ShaderDescriptors.RadialGradientCentered;
                    result = device.TryGetCachedPixelShader(descriptor, out radialShader);
                    if (result < 0) return result;
                    if (radialShader is null) return Direct3D9Factory.InternalErrorHResult;
                }
                result = Direct3D9InteropColorSource.TryCreateFromTexels(device.Device, texels, out upload);
                if (result < 0) return result;
                if (upload is null) return Direct3D9Factory.InternalErrorHResult;
                float normalizer = 1f / texels.Length;
                // Radial coordinates describe a circle; only the pixel shader maps them to the ramp.
                Matrix3x2 uv = gradient.SampleToTexture * Matrix3x2.CreateScale(normalizer, gradient.IsRadial ? normalizer : 1);
                // Reflect already contains the reversed half of the period.
                var address = gradient.Spread == MilGradientSpreadMethod.Pad ? Textureaddress.Clamp : Textureaddress.Wrap;
                textureSource = upload.CreatePipelineColorSource(device, uv, MilBitmapInterpolationMode.Linear, address, Textureaddress.Clamp);
            }
            brush = new(
                static (MilCompositingMode _, Direct3D9PathHardwareBrush _, nint _, Direct3D9PathBrushContext _, out Direct3D9PathPipelineDescription? description) =>
                { description = null; return Direct3D9Factory.NotImplementedHResult; },
                (MilCompositingMode mode, Direct3D9PathHardwareBrush _, nint _, Direct3D9PathBrushContext _, out Direct3D9PathPipelineDescription? description) =>
                {
                    description = null;
                    var source = textureSource ?? new Direct3D9PipelineColorSource(Direct3D9ColorSourceType.Constant, static () => 0,
                        SendBuilderConstantVertexMapping: (builder, location) => builder?.SetConstantMapping(location, fill.Color) ?? 0);
                    draw ??= new Direct3D9ProductionVertexDraw(device);
                    var output = Direct3D9VertexFormatAttribute.Xyz | Direct3D9VertexFormatAttribute.Diffuse;
                    if (textureSource is not null) output |= Direct3D9VertexFormatAttribute.Uv1;
                    owner = new(draw, Direct3D9VertexFormatAttribute.Xy, output, Direct3D9VertexFormatAttribute.Diffuse);
                    int result;
                    state = new(device, source, mode, textureSource is null, radialShader, fill.Texture);
                    Direct3D9ProductionPipelineInitializer? initializer;
                    if (textureSource is not null)
                    {
                        result = Direct3D9ProductionPipelineBuilder.BuildFixedFunction(source, owner, state, out initializer);
                    }
                    else
                    {
                        initializer = new([source], owner, state,
                            mappings: [new(source, Direct3D9VertexFormatAttribute.Diffuse, IsConstant: true)]);
                        result = 0;
                    }
                    if (initializer is not null) description = new(initializer, null, true);
                    return result;
                }, static () => { });
            return 0;
        }

        int CreateGeometry(Direct3D9PathClipperState _, out Direct3D9PathGeometryGenerator? geometry)
        {
            geometry = new(_ => SendScans(owner, fill.Coverage, renderingBounds, device.ViewportCache.Y), static () => { });
            return 0;
        }
    }

    private static int SendScans(Direct3D9VertexPipelineOwner? owner, SoftwareImageCoverage coverage,
        Direct3D9SurfaceRect bounds, int viewportTop)
    {
        if (owner is null) return Direct3D9Factory.InternalErrorHResult;
        List<Direct3D9CoverageInterval> intervals = [];
        bool empty = true;
        for (int y = bounds.Top; y < bounds.Bottom; y++)
        {
            intervals.Clear();
            int previous = 0;
            for (int x = bounds.Left; x < bounds.Right; x++)
            {
                int samples = coverage.GetCoverage(x, y);
                if (samples == previous) continue;
                intervals.Add(new(x, samples));
                previous = samples;
            }
            if (intervals.Count == 0) continue;
            if (previous != 0) intervals.Add(new(bounds.Right, 0));
            intervals.Add(new(int.MaxValue, 0));
            int hr = owner.AddComplexScan(y, intervals, viewportTop, []);
            if (hr < 0) return hr;
            empty = false;
        }
        return empty ? Direct3D9Factory.EmptyFillHResult : 0;
    }
}
