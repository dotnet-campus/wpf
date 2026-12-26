using System.Runtime.Versioning;
using Silk.NET.Direct3D9;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
[SupportedOSPlatform("windows5.1.2600")]
public sealed unsafe class Direct3D9ProductionVertexDrawTests
{
    [TestMethod]
    public void WhenExpandedBatchesDrawThenFlexibleFormatAndNativePrimitiveKindsAreUsed()
    {
        List<string> calls = [];
        using Direct3D9Device device = CreateDevice(calls);
        Direct3D9ProductionVertexDraw draw = new(device);

        int triangleResult = draw.Draw(Direct3D9BuilderPrimitiveKind.TriangleList, new Direct3D9ExpandedVertex[3], []);
        int lineResult = draw.Draw(Direct3D9BuilderPrimitiveKind.LineList, new Direct3D9ExpandedVertex[2], []);

        Assert.AreEqual(
            (0, 0, $"Fvf:{(uint) (D3D9.FvfXyz | D3D9.FvfDiffuse | D3D9.FvfTex8)}|Draw:PTTrianglelist:1:80|Draw:PTLinelist:1:80"),
            (triangleResult, lineResult, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenExpandedIndexedBatchDrawsThenDirectIndexedPathReceivesVerticesAndIndices()
    {
        List<string> calls = [];
        using Direct3D9Device device = CreateDevice(calls);
        Direct3D9ProductionVertexDraw draw = new(device);

        int result = draw.Draw(Direct3D9BuilderPrimitiveKind.IndexedTriangleList, new Direct3D9ExpandedVertex[3], [0, 1, 2]);

        Assert.AreEqual(
            (0, $"Fvf:{(uint) (D3D9.FvfXyz | D3D9.FvfDiffuse | D3D9.FvfTex8)}|Indexed:3:1:0,1,2:80"),
            (result, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenExpandedBatchShapeIsInvalidThenDrawIsRejectedBeforeNativeSubmission()
    {
        List<string> calls = [];
        using Direct3D9Device device = CreateDevice(calls);
        Direct3D9ProductionVertexDraw draw = new(device);

        int result = draw.Draw(Direct3D9BuilderPrimitiveKind.TriangleList, new Direct3D9ExpandedVertex[2], []);

        Assert.AreEqual(
            (Direct3D9Factory.InvalidArgumentHResult, false, $"Fvf:{(uint) (D3D9.FvfXyz | D3D9.FvfDiffuse | D3D9.FvfTex8)}"),
            (result, draw.SubmissionAttempted, string.Join('|', calls)));
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    public void WhenBatchFailsThenProductionBuilderPreservesSubmissionAttempt(int failAtDraw)
    {
        List<string> calls = [];
        using var device = CreateDevice(calls, failAtDraw);
        var draw = new Direct3D9ProductionVertexDraw(device);
        using var owner = new Direct3D9VertexPipelineOwner(draw, Direct3D9VertexFormatAttribute.Xy,
            Direct3D9VertexFormatAttribute.Xyz | Direct3D9VertexFormatAttribute.Diffuse, Direct3D9VertexFormatAttribute.Diffuse);
        Assert.AreEqual(0, owner.CreateBuilder(null));
        Assert.AreEqual(0, owner.FinalizeMappings());
        owner.BeginBuilding();
        owner.AddTriangleListVertices(new Direct3D9ExpandedVertex[3]);
        owner.Builder!.AddLineListVertices(new Direct3D9ExpandedVertex[2]);

        int result = owner.FlushTryGetVertexBuffer();

        Assert.AreEqual((Direct3D9Factory.NotImplementedHResult, true, failAtDraw + 1), (result, draw.SubmissionAttempted, calls.Count));
    }

    private static Direct3D9Device CreateDevice(List<string> calls, int failAtDraw = 0)
    {
        int drawCount = 0;
        Caps9 capabilities = default;
        capabilities.MaxPrimitiveCount = ushort.MaxValue;
        return new Direct3D9Device(
            null,
            null,
            0,
            Devtype.Hal,
            0,
            default,
            capabilities: capabilities,
            recordSuccessfulPresent: static () => 0,
            setFlexibleVertexFormat: format =>
            {
                calls.Add($"Fvf:{format}");
                return 0;
            },
            setStreamSource: static (_, _, _, _) => 0,
            setIndices: static _ => 0,
            drawPrimitiveUp: (type, count, _, stride) =>
            {
                calls.Add($"Draw:{type}:{count}:{stride}");
                return ++drawCount == failAtDraw ? Direct3D9Factory.NotImplementedHResult : 0;
            },
            drawIndexedTriangleListUp: (vertexCount, primitiveCount, indices, _, stride) =>
            {
                calls.Add($"Indexed:{vertexCount}:{primitiveCount}:{indices[0]},{indices[1]},{indices[2]}:{stride}");
                return 0;
            });
    }
}
