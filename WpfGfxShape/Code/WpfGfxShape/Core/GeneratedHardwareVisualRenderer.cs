using System.Runtime.InteropServices;
using Silk.NET.Direct3D9;

namespace WpfGfxShape.Core;

internal static class GeneratedHardwareVisualRenderer
{
    internal static int Render(GeneratedVisualResource visual, Direct3D9Device device,
        Direct3D9SurfaceRenderTarget target, uint width, uint height)
    {
        int hr = FrozenVisualTree.CapturePure(visual, [], out var tree);
        if (hr < 0)
        {
            PartitionScheduler.RecordCommandFailure(0, "Window.CapturePure"u8, hr);
            return hr;
        }
        using (tree)
        {
            if (tree is null) return Direct3D9Factory.InvalidCallHResult;
            hr = Visit(tree, device, target, GeneratedImageTransform.Identity,
                new(0, 0, checked((int)width), checked((int)height)), 0);
            if (hr < 0) PartitionScheduler.RecordCommandFailure(0, "Window.Visit"u8, hr);
            return hr;
        }
    }

    internal static int Visit(FrozenVisualTree visual, Direct3D9Device device,
        Direct3D9SurfaceRenderTarget target, GeneratedImageTransform parent,
        Direct3D9SurfaceRect? inheritedClip, int depth, uint inheritedBitmapScaling = 0)
    {
        if (depth > 256 || visual.Alpha != 1 || visual.AlphaMask is not null)
            return Direct3D9Factory.NotImplementedHResult;
        var transform = parent.Prepend(new(1, 1, visual.Offset.X, visual.Offset.Y)).Prepend(visual.Transform);
        if (!GeneratedImageClip.TryIntersect(visual.Clip?.Geometry, transform, inheritedClip, out var clip))
            return Direct3D9Factory.NotImplementedHResult;
        if (visual.HasUnsupportedEffect) return Direct3D9Factory.NotImplementedHResult;
        if (visual.Effect is { } invocation)
        {
            if (invocation.CaptureResult < 0) return invocation.CaptureResult;
            if (!GeneratedImageContentBounds.TryGet(visual, out var contentBounds))
                return Direct3D9Factory.NotImplementedHResult;
            int scopeResult = GeneratedShaderInputScope.TryCreate(contentBounds, invocation.Data.Command,
                transform, out var scope);
            if (scopeResult == Direct3D9Factory.ClippedToEmptyHResult) return 0;
            if (scopeResult < 0) return scopeResult;
            int captureResult = GeneratedVisualRenderer.DrawingSnapshot.RealizeTree(visual, contentBounds,
                scope.InputTransform, scope.Width, scope.Height, visual.BitmapScalingMode ?? 0,
                true, out var inputSnapshot);
            if (captureResult < 0) return captureResult;
            if (inputSnapshot is null) return Direct3D9Factory.InvalidCallHResult;
            GeneratedVisualRenderer.VisualSnapshot input;
            try { input = new(inputSnapshot); }
            catch (OutOfMemoryException) { inputSnapshot.Dispose(); throw; }
            using (input)
                return target.DrawBitmap(() => GeneratedHardwareShaderEffect.Render(invocation, device, target,
                    clip, scope, contentBounds, input));
        }
        return DrawContents(visual, device, target, transform, clip, depth, visual.BitmapScalingMode ?? inheritedBitmapScaling);
    }

    private static int DrawContents(FrozenVisualTree visual, Direct3D9Device device,
        Direct3D9SurfaceRenderTarget target, GeneratedImageTransform transform,
        Direct3D9SurfaceRect? clip, int depth, uint bitmapScaling)
    {
        int drawResult = Draw(visual.Instructions, device, target, transform, clip,
            visual.BitmapScalingMode ?? 0, visual.CompositingMode ?? MilCompositingMode.SourceOver, visual, bitmapScaling);
        if (drawResult < 0)
        {
            PartitionScheduler.RecordCommandFailure(0,
                System.Text.Encoding.UTF8.GetBytes($"Window.Draw depth={depth} kinds={string.Join(',', visual.Instructions.Select(static item => item.Kind))}"), drawResult);
            return drawResult;
        }
        foreach (var child in visual.Children)
        {
            int hr = Visit(child, device, target, transform, clip, depth + 1, bitmapScaling);
            if (hr < 0) return hr;
        }
        return 0;
    }

    internal static int Draw(IReadOnlyList<GeneratedRenderDataInstruction> instructions,
        Direct3D9Device device, Direct3D9SurfaceRenderTarget target,
        GeneratedImageTransform transform, Direct3D9SurfaceRect? clip, uint scaling,
        MilCompositingMode compositing, FrozenVisualTree? frozen = null, uint? bitmapScaling = null)
    {
        var stack = new Stack<(GeneratedImageTransform Transform, Direct3D9SurfaceRect? Clip)>();
        foreach (var instruction in instructions)
        {
            if (instruction.Kind == GeneratedRenderDataKind.PushTransform)
            {
                if (!GeneratedImageTransform.TryResolve(instruction.ResourceSlots[0], out var local))
                    return Direct3D9Factory.NonInvertibleMatrixHResult;
                stack.Push((transform, clip)); transform = transform.Prepend(local); continue;
            }
            if (instruction.Kind == GeneratedRenderDataKind.PushClip)
            {
                if (!GeneratedImageClip.TryIntersect(instruction.ResourceSlots[0], transform, clip, out var next))
                    return Direct3D9Factory.NotImplementedHResult;
                stack.Push((transform, clip)); clip = next; continue;
            }
            if (instruction.Kind == GeneratedRenderDataKind.Pop)
            {
                if (!stack.TryPop(out var previous)) return Direct3D9Factory.UceMalformedPacketHResult;
                (transform, clip) = previous; continue;
            }
            if (GeneratedHardwareGradientGeometry.HasGradient(instruction))
            {
                int gradientResult = GeneratedHardwareGradientGeometry.Draw(instruction, device, target, transform, clip, compositing);
                if (gradientResult < 0) return gradientResult;
                continue;
            }
            if (instruction.Kind is GeneratedRenderDataKind.DrawRectangle or GeneratedRenderDataKind.DrawRectangleAnimate
                or GeneratedRenderDataKind.DrawRoundedRectangle or GeneratedRenderDataKind.DrawRoundedRectangleAnimate)
            {
                int rectangleResult = GeneratedHardwareRectangle.Draw(instruction, device, target, transform, clip, compositing);
                if (rectangleResult < 0) return rectangleResult;
                continue;
            }
            if (instruction.Kind == GeneratedRenderDataKind.DrawGeometry)
            {
                int geometryResult = GeneratedHardwareCacheGeometry.Draw(instruction, frozen, device,
                    target, transform, clip, scaling, compositing);
                if (geometryResult < 0) return geometryResult;
                continue;
            }
            if (instruction.Kind is GeneratedRenderDataKind.DrawVideo or GeneratedRenderDataKind.DrawVideoAnimate)
            {
                int videoResult = DrawVideo(instruction, device, target, transform, clip, scaling, compositing);
                if (videoResult < 0) return videoResult;
                continue;
            }
            if (instruction.Kind is not (GeneratedRenderDataKind.DrawImage or GeneratedRenderDataKind.DrawImageAnimate))
                return Direct3D9Factory.NotImplementedHResult;
            if (instruction.ResourceSlots[0] is GeneratedBitmapSourceResource or GeneratedDoubleBufferedBitmapResource)
            {
                int bitmapResult = DrawWic(instruction, frozen, device, target, transform, clip,
                    instruction.ResourceSlots[0] is GeneratedBitmapSourceResource ? bitmapScaling ?? scaling : scaling, compositing);
                if (bitmapResult < 0) return bitmapResult;
                continue;
            }
            if (instruction.ResourceSlots[0] is not GeneratedD3DImageResource image)
                return Direct3D9Factory.NotImplementedHResult;
            MilRectD rectangle = MemoryMarshal.Read<MilRectD>(instruction.Data.Span);
            if (instruction.Kind == GeneratedRenderDataKind.DrawImageAnimate
                && instruction.ResourceSlots[1] is GeneratedValueResource<MilRectD> animated)
                rectangle = animated.Value;
            if (rectangle.Width <= 0 || rectangle.Height <= 0) continue;
            MilRectD contentBounds = image.GetBounds();
            if (contentBounds.Width <= 0 || contentBounds.Height <= 0) continue;
            var sourceBounds = new Direct3D9PointAndSizeRect(0, 0,
                checked((int)Math.Ceiling(contentBounds.Width)),
                checked((int)Math.Ceiling(contentBounds.Height)));
            if (!transform.TryInvert(out var inverse)) return Direct3D9Factory.NonInvertibleMatrixHResult;
            var uv = new System.Numerics.Matrix3x2(
                (float)(inverse.ScaleX / rectangle.Width), (float)(inverse.M12 / rectangle.Height),
                (float)(inverse.M21 / rectangle.Width), (float)(inverse.ScaleY / rectangle.Height),
                (float)((inverse.X - rectangle.X) / rectangle.Width),
                (float)((inverse.Y - rectangle.Y) / rectangle.Height));
            int sourceResult = image.TryCreateDependentPipelineColorSource(device, uv,
                scaling == 1 ? MilBitmapInterpolationMode.NearestNeighbor : MilBitmapInterpolationMode.Linear,
                Textureaddress.Clamp, Textureaddress.Clamp, out var source);
            if (sourceResult < 0) return sourceResult;
            if (source is null) continue;
            if (compositing is not (MilCompositingMode.SourceOver or MilCompositingMode.SourceCopy))
                return Direct3D9Factory.NotImplementedHResult;
            using var operations = new GeneratedHardwareBitmapOperations(device, target, source,
                transform.Prepend(new(rectangle.Width / sourceBounds.Width,
                    rectangle.Height / sourceBounds.Height,
                    rectangle.X - sourceBounds.X * rectangle.Width / sourceBounds.Width,
                    rectangle.Y - sourceBounds.Y * rectangle.Height / sourceBounds.Height)),
                clip ?? new Direct3D9SurfaceRect(0, 0, int.MaxValue, int.MaxValue), compositing);
            int hr = target.ProductionDrawBitmap(
                new Direct3D9BitmapDrawState(System.Numerics.Matrix4x4.Identity, sourceBounds),
                operations.BitmapSource, 0, operations.Operations);
            if (hr < 0) return hr;
        }
        return stack.Count == 0 ? 0 : Direct3D9Factory.UceMalformedPacketHResult;
    }

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<GeneratedMediaPlayerResource, HashSet<string>> VideoPhases = new();

    private static void RecordVideoPhase(GeneratedMediaPlayerResource video, string phase, int result, Av.SystemVideoSample? sample)
    {
        string? path = Environment.GetEnvironmentVariable("WPFGFX_DIAGNOSTIC_LOG");
        if (string.IsNullOrWhiteSpace(path)) return;
        HashSet<string> phases = VideoPhases.GetOrCreateValue(video);
        lock (phases)
        {
            if (!phases.Add($"{phase}/{result:X8}/{sample is not null}")) return;
            System.IO.File.AppendAllText(path, $"HWDrawVideo tick={Environment.TickCount64} resource={System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(video)} phase={phase} hr=0x{result:X8} source={sample is not null} pts={sample?.Timestamp}{Environment.NewLine}");
        }
    }

    private static int DrawVideo(GeneratedRenderDataInstruction instruction,
        Direct3D9Device device, Direct3D9SurfaceRenderTarget target, GeneratedImageTransform transform,
        Direct3D9SurfaceRect? clip, uint scaling, MilCompositingMode compositing)
    {
        if (instruction.ResourceSlots[0] is not GeneratedMediaPlayerResource video) return 0;
        int hr = video.AcquireSystemFrame(out var sample);
        RecordVideoPhase(video, "acquire", hr, sample);
        try
        {
            if (hr < 0) return hr;
            if (sample is null) return 0;
            hr = DrawWic(instruction, null, device, target, transform, clip, scaling, compositing, sample.Source);
            RecordVideoPhase(video, "draw-wic-upload-target", hr, sample);
            return hr;
        }
        finally
        {
            sample?.Dispose();
            RecordVideoPhase(video, "lease-released", hr, sample);
        }
    }

    private static unsafe int DrawWic(GeneratedRenderDataInstruction instruction, FrozenVisualTree? frozen,
        Direct3D9Device device, Direct3D9SurfaceRenderTarget target, GeneratedImageTransform transform,
        Direct3D9SurfaceRect? clip, uint scaling, MilCompositingMode compositing, nint videoSource = 0)
    {
        var resource = instruction.ResourceSlots[0]!;
        FrozenBrush? local = null;
        var captured = frozen?.ImageBrush(resource);
        nint bitmap = 0, wic = 0;
        try
        {
            int hr;
            if (videoSource != 0)
            {
                // A video lease exposes MIL pixel formats, not WIC format GUIDs.
                hr = WpfGfxShape.Abi.MilBitmapSourceAdapter.Create(videoSource, out nint wicSource);
                wic = wicSource;
            }
            else
            {
                if (captured is null)
                {
                    int capture = FrozenBrush.CaptureSourcePure(resource, out local);
                    if (capture < 0) return capture;
                    captured = local;
                }
                if (captured is null || !captured.HasContent) return 0;
                bitmap = captured.AcquireSource();
                Guid sourceId = new("00000120-a8f2-4877-ba0a-fd2b6645fb94");
                nint wicSource = 0;
                hr = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(void***)bitmap)[0])(bitmap, &sourceId, &wicSource);
                wic = wicSource;
            }
            if (hr < 0) return hr;
            uint sourceWidth, sourceHeight;
            hr = ((delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)(*(void***)wic)[3])(wic, &sourceWidth, &sourceHeight);
            if (hr < 0) return hr;
            uint width = sourceWidth, height = sourceHeight;
            if (width == 0 || height == 0) return 0;
            MilRectD rectangle = MemoryMarshal.Read<MilRectD>(instruction.Data.Span);
            if (instruction.Kind is GeneratedRenderDataKind.DrawImageAnimate or GeneratedRenderDataKind.DrawVideoAnimate
                && instruction.ResourceSlots[1] is GeneratedValueResource<MilRectD> animated)
                rectangle = animated.Value;
            if (rectangle.Width <= 0 || rectangle.Height <= 0) return 0;
            if (!transform.TryInvert(out var inverse)) return Direct3D9Factory.NonInvertibleMatrixHResult;
            if (compositing is not (MilCompositingMode.SourceOver or MilCompositingMode.SourceCopy))
                return Direct3D9Factory.NotImplementedHResult;
            Format targetFormat = target.GetDirect3DTextureFormat();
            bool floating = targetFormat == Format.A32B32G32R32f;
            var uv = new System.Numerics.Matrix3x2(
                (float)(inverse.ScaleX / rectangle.Width), (float)(inverse.M12 / rectangle.Width),
                (float)(inverse.M21 / rectangle.Height), (float)(inverse.ScaleY / rectangle.Height),
                (float)((inverse.X - rectangle.X) / rectangle.Width),
                (float)((inverse.Y - rectangle.Y) / rectangle.Height));
            bool ordinaryBitmap = videoSource == 0 && resource is GeneratedBitmapSourceResource;
            uint nearestMode = ordinaryBitmap ? (uint)MilBitmapScalingMode.NearestNeighbor : 1u;
            var interpolation = scaling == nearestMode ? MilBitmapInterpolationMode.NearestNeighbor : MilBitmapInterpolationMode.Linear;
            if (ordinaryBitmap && (targetFormat is Format.A8R8G8B8 or Format.X8R8G8B8 or Format.A32B32G32R32f)
                && Direct3D9NaturalBitmapCache.CanCache(bitmap))
            {
                Direct3D9InteropColorSource? fallback = null;
                IDisposable? temporary = null;
                Direct3D9PipelineColorSource? natural = null;
                bool probed = false, needsSoftwareTiles = false;
                Direct3D9PathBrushContext? brushContext = null;
                var bitmapToDevice = transform.Prepend(new(rectangle.Width / width, rectangle.Height / height, rectangle.X, rectangle.Y));
                var bitmapMatrix = new System.Numerics.Matrix3x2((float)bitmapToDevice.ScaleX, (float)bitmapToDevice.M12,
                    (float)bitmapToDevice.M21, (float)bitmapToDevice.ScaleY, (float)bitmapToDevice.X, (float)bitmapToDevice.Y);
                var state = new Direct3D9BitmapColorSourceDeviceState(device,
                    () => fallback is null ? null : (IDirect3DBaseTexture9*)fallback.Texture,
                    interpolation, Textureaddress.Clamp, Textureaddress.Clamp, false, null, uv);
                var deferred = state.CreatePipelineColorSource(() =>
                {
                    if (natural is not null) return natural.Realize();
                    if (fallback is not null) return 0;
                    return UploadBitmap(out fallback);
                });
                try
                {
                    return DrawBitmapSource(deferred with
                    {
                        SendBuilderVertexMapping = (builder, location) =>
                        {
                            if (!probed)
                            {
                                var bounds = new Direct3D9DelayedBounds();
                                if (brushContext is not { } context) return Direct3D9Factory.InvalidCallHResult;
                                var render = context.RenderingBounds;
                                bounds.SetBoundsRectAndInverseTransform(new(render.Left + 0.5f, render.Top + 0.5f,
                                    render.Right - 0.5f, render.Bottom - 0.5f), bitmapMatrix);
                                int result = TryGetNaturalBitmapProperties(device, bitmap, rectangle, transform, width, height,
                                    scaling, interpolation, out var properties, bounds, context.CanFallback);
                                if (result < 0)
                                {
                                    needsSoftwareTiles = result == Direct3D9Factory.NotImplementedHResult;
                                    return result;
                                }
                                if (properties.Width != 0)
                                {
                                    properties = Direct3D9NaturalBitmapCache.GetContainingProperties(device, bitmap, properties);
                                    var coordinates = uv;
                                    if (properties.OnlyContainsSubRectangleOfSource)
                                    {
                                        result = Direct3D9BitmapColorSourceTransform.Calculate(bitmapMatrix,
                                            properties.LayoutU.Length, properties.LayoutV.Length, width, height,
                                            properties.Width, properties.Height, properties.SourceContained,
                                            properties.LayoutU.TexelLayout, properties.LayoutV.TexelLayout, out coordinates);
                                        if (result < 0) return result;
                                    }
                                    natural = Direct3D9NaturalBitmapCache.CreateDrawSource(device, bitmap, properties, coordinates, value => temporary = value);
                                }
                                probed = true;
                            }
                            return (natural ?? deferred).SendBuilderVertexMapping!(builder, location);
                        },
                        SendDeviceStates = (stage, sampler) => natural is not null
                            ? natural.SendDeviceStates!(stage, sampler) : deferred.SendDeviceStates!(stage, sampler)
                    }, context => brushContext = context, (_, _, _, reason) => needsSoftwareTiles
                        ? target.DrawHighQualityBitmapSoftwareTiles(bitmap, rectangle, transform, clip)
                        : reason);
                }
                finally
                {
                    fallback?.Dispose();
                    temporary?.Dispose();
                }
            }

            hr = UploadBitmap(out var uploaded);
            if (hr < 0) return hr;
            using (uploaded)
            {
                if (uploaded is null) return Direct3D9Factory.InvalidCallHResult;
                return DrawBitmapSource(uploaded.CreatePipelineColorSource(device, uv, interpolation,
                    Textureaddress.Clamp, Textureaddress.Clamp));
            }

            int UploadBitmap(out Direct3D9InteropColorSource? source)
            {
                source = null;
                nint input = 0;
                try
                {
                    Guid format = new(floating ? "6fddc324-4e03-4bfe-b185-3d77768dc91a" : "6fddc324-4e03-4bfe-b185-3d77768dc910");
                    int result = WpfGfxShape.Abi.BitmapFormatConverter.Create(wic, format, out input);
                    if (result < 0) return result;
                    var description = new SurfaceDesc { Width = width, Height = height,
                        Format = floating ? Format.A32B32G32R32f : Format.A8R8G8B8 };
                    return Direct3D9InteropColorSource.TryCreateFromBitmap(device.Device, description, input, out source);
                }
                finally { Direct3D9Factory.Release(input); }
            }

            int DrawBitmapSource(Direct3D9PipelineColorSource source, Action<Direct3D9PathBrushContext>? setBounds = null,
                Direct3D9SoftwareFillBitmapPath? softwareFill = null)
            {
                using var operations = new GeneratedHardwareBitmapOperations(device, target, source,
                    transform.Prepend(new(rectangle.Width / width, rectangle.Height / height, rectangle.X, rectangle.Y)),
                    clip ?? new(0, 0, int.MaxValue, int.MaxValue), compositing, setBitmapBounds: setBounds, softwareFill: softwareFill);
                return target.ProductionDrawBitmap(new(System.Numerics.Matrix4x4.Identity,
                    new Direct3D9PointAndSizeRect(0, 0, checked((int)width), checked((int)height))),
                    operations.BitmapSource, 0, operations.Operations, useEffectiveTargetClip: ordinaryBitmap);
            }
        }
        finally
        {
            Direct3D9Factory.Release(wic);
            Direct3D9Factory.Release(bitmap);
            local?.Dispose();
        }
    }

    internal static unsafe int TryGetNaturalBitmapProperties(Direct3D9Device device, nint bitmap,
        MilRectD rectangle, GeneratedImageTransform transform, uint width, uint height, uint scaling,
        MilBitmapInterpolationMode interpolation, out Direct3D9BitmapRealizationProperties properties,
        Direct3D9DelayedBounds? samplingBounds = null, bool canFallback = true)
    {
        properties = default;
        MilPixelFormat format;
        var getFormat = (delegate* unmanaged[Stdcall]<nint, MilPixelFormat*, int>)(*(void***)bitmap)[4];
        int result = getFormat(bitmap, &format);
        if (result < 0) return result;
        result = device.GetSupportedTextureFormat(format, MilPixelFormat.Pbgra32Bpp, false, out var chosen);
        if (result < 0 || chosen is not (MilPixelFormat.Bgr32Bpp or MilPixelFormat.Pbgra32Bpp)) return 0;

        uint filteredWidth = width, filteredHeight = height;
        if (scaling == (uint)MilBitmapScalingMode.HighQuality)
        {
            var bitmapToDevice = transform.Prepend(new(rectangle.Width / width, rectangle.Height / height, rectangle.X, rectangle.Y));
            float m11 = (float)bitmapToDevice.ScaleX, m12 = (float)bitmapToDevice.M12;
            float m21 = (float)bitmapToDevice.M21, m22 = (float)bitmapToDevice.ScaleY;
            float sx = MathF.Sqrt(m11 * m11 + m12 * m12), sy = MathF.Sqrt(m21 * m21 + m22 * m22);
            if (!float.IsFinite(sx) || !float.IsFinite(sy)) return 0;
            filteredWidth = Direct3D9SoftwareImageRenderer.ComputePrefilterSize(width, sx, MathF.Sqrt(2));
            filteredHeight = Direct3D9SoftwareImageRenderer.ComputePrefilterSize(height, sy, MathF.Sqrt(2));
        }

        properties = new(interpolation, Direct3D9TextureMipMapLevel.One, MilBitmapWrapMode.Extend,
            chosen, IsMinimumRealizationRectComputed: false, width, height, filteredWidth, filteredHeight)
        {
            RequiresFormatConversion = format != chosen,
            SourceContained = new(0, 0, filteredWidth, filteredHeight),
            LayoutU = new(filteredWidth, Direct3D9TexelLayout.Natural, Textureaddress.Clamp),
            LayoutV = new(filteredHeight, Direct3D9TexelLayout.Natural, Textureaddress.Clamp)
        };
        uint maxWidth = device.MaximumTextureWidth, maxHeight = device.MaximumTextureHeight;
        if (filteredWidth > maxWidth || filteredHeight > maxHeight)
        {
            if (maxWidth == 0 || maxHeight == 0 || samplingBounds is null) { properties = default; return 0; }
            var minimum = new Direct3D9BitmapMinimumRealizationBounds(samplingBounds);
            result = Direct3D9BitmapRealizationParameterComputer.ComputeMinimumTextureBounds(maxWidth, maxHeight, 0,
                scaling == (uint)MilBitmapScalingMode.HighQuality, canFallback, minimum.Compute, ref properties);
            if (result < 0) return result;
        }
        var contained = properties.SourceContained;
        if (!device.SupportsUnconditionalNonPowerOfTwoTextures && !device.SupportsConditionalNonPowerOfTwoTextures
            && !(System.Numerics.BitOperations.IsPow2(contained.Width) && System.Numerics.BitOperations.IsPow2(contained.Height)))
        {
            properties = default;
            return 0;
        }
        properties = properties with
        {
            LayoutU = new(contained.Width, Direct3D9TexelLayout.Natural, Textureaddress.Clamp),
            LayoutV = new(contained.Height, Direct3D9TexelLayout.Natural, Textureaddress.Clamp)
        };
        return 0;
    }
}
