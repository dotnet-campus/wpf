using Silk.NET.Direct3D9;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

internal readonly record struct Direct3D9BuilderDrawBatch(
    Direct3D9BuilderPrimitiveKind Kind,
    ReadOnlyMemory<Direct3D9ExpandedVertex> Vertices,
    ReadOnlyMemory<ushort> Indices);

internal sealed unsafe class Direct3D9ProductionPipelineFixture : IDisposable
{
    private readonly Direct3D9Device _device;
    private readonly List<string> _calls;

    internal Direct3D9ProductionVertexDraw Draw { get; }
    internal List<Direct3D9BuilderDrawBatch> Batches { get; } = [];

    internal Direct3D9ProductionPipelineFixture(List<string> calls, int failAtDraw = 0)
    {
        _calls = calls;
        _device = new Direct3D9Device(null, null, 0, Devtype.Hal, 0, default,
            capabilities: new Caps9 { MaxPrimitiveCount = ushort.MaxValue, MaxTextureBlendStages = 8, MaxSimultaneousTextures = 8 },
            recordSuccessfulPresent: static () => 0,
            setTexture: (_, texture) => { if (texture == null) calls.Add("State"); return 0; },
            setVertexShader: static _ => 0, setPixelShader: static _ => 0,
            setRenderState: static (_, _) => 0, setTextureStageState: static (_, _, _) => 0,
            setFlexibleVertexFormat: static _ => 0, setStreamSource: static (_, _, _, _) => 0,
            setIndices: static _ => 0,
            drawPrimitiveUp: (type, count, data, _) =>
            {
                var kind = type switch
                {
                    Primitivetype.Trianglelist => Direct3D9BuilderPrimitiveKind.TriangleList,
                    Primitivetype.Trianglestrip => Direct3D9BuilderPrimitiveKind.TriangleStrip,
                    Primitivetype.Linelist => Direct3D9BuilderPrimitiveKind.LineList,
                    _ => throw new AssertFailedException(),
                };
                uint length = type switch
                {
                    Primitivetype.Trianglelist => count * 3,
                    Primitivetype.Trianglestrip => count + 2,
                    _ => count * 2,
                };
                calls.Add($"Draw:{kind}:{length}");
                Batches.Add(new(kind, new ReadOnlySpan<Direct3D9ExpandedVertex>(data, (int)length).ToArray(), default));
                return Batches.Count == failAtDraw ? Direct3D9Factory.InvalidCallHResult : 0;
            },
            drawIndexedTriangleListUp: (length, count, indices, data, _) =>
            {
                Batches.Add(new(Direct3D9BuilderPrimitiveKind.IndexedTriangleList,
                    new ReadOnlySpan<Direct3D9ExpandedVertex>(data, (int)length).ToArray(),
                    new ReadOnlySpan<ushort>(indices, (int)count * 3).ToArray()));
                return 0;
            });
        Draw = new Direct3D9ProductionVertexDraw(_device);
    }

    internal void ChangeTexture() => Assert.AreEqual(0, _device.ForceSetTexture(0, (IDirect3DBaseTexture9*)1));

    internal Direct3D9ProductionPipelineState State(Direct3D9PipelineColorSource source) =>
        new(_device, source, MilCompositingMode.SourceOver, true);

    internal static Direct3D9ProductionPipelineInitializer Create(List<string> calls, string realization)
    {
        var fixture = new Direct3D9ProductionPipelineFixture(calls);
        return fixture.CreateInitializer(realization, owned: fixture);
    }

    internal Direct3D9ProductionPipelineInitializer CreateInitializer(string realization,
        Direct3D9PipelineColorSource? source = null, IDisposable? owned = null)
    {
        var owner = new Direct3D9VertexPipelineOwner(Draw,
            Direct3D9VertexFormatAttribute.Xy | Direct3D9VertexFormatAttribute.Diffuse,
            Direct3D9VertexFormatAttribute.Xyz | Direct3D9VertexFormatAttribute.Diffuse,
            Direct3D9VertexFormatAttribute.Diffuse);
        source ??= new Direct3D9PipelineColorSource(Direct3D9ColorSourceType.Texture,
            () => { _calls.Add(realization); return 0; });
        return new([source], owner, State(source), [new Lifetime(_calls, "ReleaseColors"), owned]);
    }

    internal sealed class Lifetime(List<string> calls, string name) : IDisposable
    {
        public void Dispose() => calls.Add(name);
    }

    public void Dispose() => _device.Dispose();
}
