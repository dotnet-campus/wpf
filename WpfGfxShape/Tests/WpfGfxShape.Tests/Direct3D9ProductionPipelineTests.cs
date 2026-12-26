using System.Numerics;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class Direct3D9ProductionPipelineTests
{
    [TestMethod]
    public void WhenGeometryIsEmptyWithoutOutsideBoundsThenPipelineStaysLazy()
    {
        List<string> calls = [];
        Direct3D9ProductionPipelineInitializer initializer = CreateInitializer(calls);
        using Direct3D9PathGeometryGenerator geometry = new(static _ => Direct3D9Factory.EmptyFillHResult, static () => { });
        Assert.AreEqual(0, initializer.Initialize(geometry, null, true, out Direct3D9Pipeline? pipeline));

        int result = pipeline!.Execute();

        Assert.AreEqual((0, string.Empty), (result, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenEmptyGeometryHasOutsideBoundsThenOutsideGeometryRealizesAndDraws()
    {
        List<string> calls = [];
        Direct3D9ProductionPipelineInitializer initializer = CreateInitializer(calls);
        using Direct3D9PathGeometryGenerator geometry = new(static _ => Direct3D9Factory.EmptyFillHResult, static () => { });
        Assert.AreEqual(0, initializer.Initialize(
            geometry,
            new Direct3D9SurfaceRect(0, 0, 4, 4),
            false,
            out Direct3D9Pipeline? pipeline));

        int result = pipeline!.Execute();

        Assert.AreEqual((0, "Realize|State|Draw:TriangleStrip:6"), (result, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenPipelineExecutesTwiceThenSecondPassUsesCachedVertexBuffer()
    {
        List<string> calls = [];
        using var fixture = new Direct3D9ProductionPipelineFixture(calls);
        var initializer = fixture.CreateInitializer("Realize");
        using Direct3D9PathGeometryGenerator geometry = new(builder =>
        {
            calls.Add("Geometry");
            builder.AddTriangleListVertices(Vertex(0, 0), Vertex(1, 0), Vertex(0, 1));
            return 0;
        }, static () => { });
        Assert.AreEqual(0, initializer.Initialize(geometry, null, true, out Direct3D9Pipeline? pipeline));

        int first = pipeline!.Execute();
        fixture.ChangeTexture();
        int second = pipeline.Execute();

        Assert.AreEqual(
            (0, 0, "Geometry|Realize|State|Draw:TriangleList:3|State|Draw:TriangleList:3"),
            (first, second, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenComplexScanIsSentThenItUsesTheProductionBuilder()
    {
        List<string> calls = [];
        Direct3D9ProductionPipelineInitializer initializer = CreateInitializer(calls);
        using Direct3D9PathGeometryGenerator geometry = new(static builder => builder.AddComplexScan(
            2, [new(0, 64), new(3, 0), new(int.MaxValue, 0)], 0, []), static () => { });
        Assert.AreEqual(0, initializer.Initialize(geometry, null, true, out Direct3D9Pipeline? pipeline));

        int result = pipeline!.Execute();

        Assert.AreEqual((0, "Realize|State|Draw:LineList:2"), (result, string.Join('|', calls)));
    }

    [TestMethod]
    [DataRow(0, 2, (int)Direct3D9BuilderPrimitiveKind.TriangleStrip)]
    [DataRow(1, 0, (int)Direct3D9BuilderPrimitiveKind.LineList)]
    public void WhenComplexScanIsFlushedThenFractionalCoverageIsRetained(int row, int vertex, int kind)
    {
        Direct3D9ExpandedVertexConverter.Create(Direct3D9VertexFormatAttribute.Xy,
            Direct3D9VertexFormatAttribute.Xyz | Direct3D9VertexFormatAttribute.Diffuse,
            Direct3D9VertexFormatAttribute.Diffuse, out var converter);
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        var builder = new Direct3D9VertexBufferBuilder(converter!, fixture.Draw, null);
        builder.FinalizeMappings();
        builder.BeginBuilding();
        builder.AddComplexScan(row, [new(0, 32), new(3, 0), new(int.MaxValue, 0)], 0, []);

        int result = builder.FlushReset();

        var batch = fixture.Batches.Single();
        Assert.AreEqual((0, kind, 0x80808080u), (result, (int)batch.Kind, batch.Vertices.Span[vertex].Diffuse));
    }

    [TestMethod]
    public void WhenMappingFailsThenBuilderAndOwnedResourcesAreReleased()
    {
        List<string> calls = [];
        Direct3D9PipelineColorSource colorSource = new(
            Direct3D9ColorSourceType.Texture,
            () => 0,
            SendBuilderVertexMapping: (_, _) => Direct3D9Factory.InvalidCallHResult);
        using var fixture = new Direct3D9ProductionPipelineFixture(calls);
        var initializer = fixture.CreateInitializer("Realize", colorSource,
            new Direct3D9ProductionPipelineFixture.Lifetime(calls, "Owned"));

        using Direct3D9PathGeometryGenerator geometry = new(static _ => throw new AssertFailedException(), static () => { });
        int result = initializer.Initialize(geometry, null, true, out Direct3D9Pipeline? pipeline);

        Assert.AreEqual(
            (Direct3D9Factory.InvalidCallHResult, true, "Owned|ReleaseColors"),
            (result, pipeline is null, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenReleasedThenCachedBufferAndColorSourcesCannotBeReused()
    {
        List<string> calls = [];
        Direct3D9ProductionPipelineInitializer initializer = CreateInitializer(calls);
        using Direct3D9PathGeometryGenerator geometry = new(static builder =>
        {
            builder.AddTriangleListVertices(Vertex(0, 0), Vertex(1, 0), Vertex(0, 1));
            return 0;
        }, static () => { });
        Assert.AreEqual(0, initializer.Initialize(geometry, null, true, out Direct3D9Pipeline? pipeline));
        Assert.AreEqual(0, pipeline!.Execute());

        pipeline.ReleaseExpensiveResources();

        Assert.ThrowsExactly<InvalidOperationException>(() => pipeline.Execute());
    }

    private static Direct3D9ProductionPipelineInitializer CreateInitializer(List<string> calls) =>
        Direct3D9ProductionPipelineFixture.Create(calls, "Realize");

    private static Direct3D9ExpandedVertex Vertex(float x, float y) => new()
    {
        X = x,
        Y = y,
        Diffuse = uint.MaxValue,
    };
}
