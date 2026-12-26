using System.Numerics;
using Silk.NET.Direct3D9;

namespace WpfGfxShape.Core;

internal sealed record GeneratedBitmapSampling(MilRectD Rectangle, GeneratedImageTransform Transform, Direct3D9SurfaceRect? Clip)
{
    internal Direct3D9PathBrushContext? BrushContext { get; set; }
    internal bool NeedsSoftwareTiles { get; set; }
}

internal sealed unsafe class GeneratedHardwareBitmapOperations(
    Direct3D9Device device, Direct3D9PipelineColorSource source, GeneratedImageTransform transform,
    Direct3D9SurfaceRect clip, MilCompositingMode compositing,
    IReadOnlyList<MilPoint2D>? triangles = null, uint diffuse = uint.MaxValue, bool solid = false)
{
    internal Direct3D9SurfaceRect Clip { get; } = clip;
    internal Direct3D9ContextState State { get; } = new(Matrix4x4.Identity, Matrix4x4.Identity,
        Matrix4x4.Identity, Matrix4x4.Identity, Cull.None, Cmpfunc.Always, false, AliasedClip: clip);

    internal MilRectF GetBounds(MilRectF bounds) => GetBounds(bounds, transform, triangles);

    internal static MilRectF GetBounds(MilRectF bounds, GeneratedImageTransform transform, IReadOnlyList<MilPoint2D>? triangles = null)
    {
        double left = bounds.Left, top = bounds.Top;
        double right = bounds.Right, bottom = bounds.Bottom;
        if (triangles is { Count: > 0 })
        {
            left = right = triangles[0].X;
            top = bottom = triangles[0].Y;
            for (int i = 1; i < triangles.Count; i++)
            {
                var point = triangles[i];
                left = Math.Min(left, point.X);
                top = Math.Min(top, point.Y);
                right = Math.Max(right, point.X);
                bottom = Math.Max(bottom, point.Y);
            }
        }
        var a = transform.Apply(left, top);
        var b = transform.Apply(right, top);
        var c = transform.Apply(left, bottom);
        var d = transform.Apply(right, bottom);
        return new((float)Math.Min(Math.Min(a.X, b.X), Math.Min(c.X, d.X)),
            (float)Math.Min(Math.Min(a.Y, b.Y), Math.Min(c.Y, d.Y)),
            (float)Math.Max(Math.Max(a.X, b.X), Math.Max(c.X, d.X)),
            (float)Math.Max(Math.Max(a.Y, b.Y), Math.Max(c.Y, d.Y)));
    }

    private Direct3D9ExpandedVertex Vertex(float x, float y)
    {
        var point = transform.Apply(x, y);
        return new() { X = (float)point.X, Y = (float)point.Y, Diffuse = diffuse };
    }

    internal int SendGeometry(Direct3D9VertexBufferBuilder builder, MilRectF bounds)
    {
        if (triangles is not null)
        {
            for (int i = 0; i < triangles.Count; i += 3)
                builder.AddTriangleListVertices(
                    Vertex((float)triangles[i].X, (float)triangles[i].Y),
                    Vertex((float)triangles[i + 1].X, (float)triangles[i + 1].Y),
                    Vertex((float)triangles[i + 2].X, (float)triangles[i + 2].Y));
        }
        else
        {
            var a = Vertex(bounds.Left, bounds.Top);
            var b = Vertex(bounds.Right, bounds.Top);
            var c = Vertex(bounds.Left, bounds.Bottom);
            var d = Vertex(bounds.Right, bounds.Bottom);
            builder.AddTriangleListVertices(a, b, c);
            builder.AddTriangleListVertices(c, b, d);
        }
        return 0;
    }

    internal Direct3D9PathPipelineDescription CreateFixedFunctionPipeline()
    {
        var draw = new Direct3D9ProductionVertexDraw(device);
        var owner = new Direct3D9VertexPipelineOwner(draw,
            Direct3D9VertexFormatAttribute.Xy | Direct3D9VertexFormatAttribute.Diffuse,
            Direct3D9VertexFormatAttribute.Xyz | Direct3D9VertexFormatAttribute.Diffuse
                | (solid ? Direct3D9VertexFormatAttribute.None : Direct3D9VertexFormatAttribute.Uv1),
            Direct3D9VertexFormatAttribute.None);
        return new(new Direct3D9ProductionPipelineInitializer([source], owner,
            new(device, source, compositing, solid), mappings: solid ? [] : null), null, true);
    }

    internal static int SendPremultipliedState(Direct3D9Device device, Direct3D9PipelineColorSource source,
        MilCompositingMode compositing, bool solid)
    {
        int hr = solid ? device.SetTexture(0, null)
            : source.SendDeviceStates?.Invoke(0, 0) ?? Direct3D9Factory.NotImplementedHResult;
        if (hr >= 0) hr = device.SetVertexShader(null);
        if (hr >= 0) hr = device.SetPixelShader(null);
        if (hr >= 0) hr = device.SetRenderState((Renderstatetype)27, compositing == MilCompositingMode.SourceOver ? 1u : 0u);
        if (hr >= 0) hr = device.SetRenderState((Renderstatetype)19, 2);
        if (hr >= 0) hr = device.SetRenderState((Renderstatetype)20, 6);
        uint operation = solid ? 2u : 4u;
        uint argument = solid ? 0u : 2u;
        if (hr >= 0) hr = device.SetTextureStageState(0, Texturestagestatetype.Colorop, operation);
        if (hr >= 0) hr = device.SetTextureStageState(0, Texturestagestatetype.Colorarg1, argument);
        if (hr >= 0) hr = device.SetTextureStageState(0, Texturestagestatetype.Colorarg2, 0);
        if (hr >= 0) hr = device.SetTextureStageState(0, Texturestagestatetype.Alphaop, operation);
        if (hr >= 0) hr = device.SetTextureStageState(0, Texturestagestatetype.Alphaarg1, argument);
        if (hr >= 0) hr = device.SetTextureStageState(0, Texturestagestatetype.Alphaarg2, 0);
        if (hr >= 0) hr = device.DisableTextureStage(1);
        return hr;
    }
}
