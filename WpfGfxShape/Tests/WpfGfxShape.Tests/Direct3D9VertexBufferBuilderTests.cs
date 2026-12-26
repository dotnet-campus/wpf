using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class Direct3D9VertexBufferBuilderTests
{
    [TestMethod]
    public void WhenOutsideBoundsContainNoShapeThenWholeBoundsAreEmittedAsTriangleStrip()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        var batches = fixture.Batches;
        var builder = CreateBuilder(fixture);
        builder.SetOutsideBounds(new Direct3D9SurfaceRect(2, 3, 8, 9), needInsideGeometry: false);
        builder.BeginBuilding();

        int result = builder.FlushReset();

        Direct3D9ExpandedVertex[] vertices = batches.Single().Vertices.ToArray();
        Assert.AreEqual(
            (0, Direct3D9BuilderPrimitiveKind.TriangleStrip, 6, 2f, 3f, 8f, 9f, 0u),
            (result, batches[0].Kind, vertices.Length, vertices[0].X, vertices[0].Y, vertices[4].X, vertices[4].Y, vertices[0].Diffuse));
    }

    [TestMethod]
    public void WhenTrapezoidStrataHaveGapThenTopGapSidesMiddleGapAndBottomAreOrdered()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        var batches = fixture.Batches;
        var builder = CreateBuilder(fixture);
        builder.SetOutsideBounds(new Direct3D9SurfaceRect(0, 0, 10, 10), needInsideGeometry: true);
        builder.BeginBuilding();

        int first = builder.PrepareStratum(2, 4, true, 3, 7);
        int second = builder.PrepareStratum(6, 8, true, -2, 12);
        int result = builder.FlushReset();

        Direct3D9ExpandedVertex[] vertices = batches.Single().Vertices.ToArray();
        Assert.AreEqual(
            (0, 0, 0, 30, 0f, 0f, -2f, 6f, 12f, 8f, 10f, 10f),
            (first, second, result, vertices.Length, vertices[0].X, vertices[0].Y, vertices[18].X, vertices[18].Y, vertices[22].X, vertices[22].Y, vertices[^1].X, vertices[^1].Y));
    }

    [TestMethod]
    public void WhenStrataAreAdjacentThenNoMiddleGapRectangleIsAdded()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        var batches = fixture.Batches;
        var builder = CreateBuilder(fixture);
        builder.SetOutsideBounds(new Direct3D9SurfaceRect(0, 0, 10, 8), needInsideGeometry: true);
        builder.BeginBuilding();
        builder.PrepareStratum(0, 4, true, 2, 5);
        builder.PrepareStratum(4, 8, true, 3, 6);

        int result = builder.FlushReset();

        Assert.AreEqual((0, 18), (result, batches.Single().Vertices.Length));
    }

    [TestMethod]
    public void WhenInsideGeometryIsDisabledThenInsideListsAreFilteredButOutsideRemains()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        var batches = fixture.Batches;
        var builder = CreateBuilder(fixture);
        builder.SetOutsideBounds(new Direct3D9SurfaceRect(0, 0, 4, 4), needInsideGeometry: false);
        builder.BeginBuilding();
        builder.AddTriangleListVertices(Vertex(1, 1), Vertex(2, 1), Vertex(1, 2));
        builder.AddLineListVertices(Vertex(0, 0), Vertex(1, 0));

        int result = builder.FlushReset();

        Assert.AreEqual((0, 1, Direct3D9BuilderPrimitiveKind.TriangleStrip), (result, batches.Count, batches[0].Kind));
    }

    [TestMethod]
    public void WhenPrimitiveKindsAreMixedThenExpansionPackingAndDrawOrderMatchNativeOrder()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        var batches = fixture.Batches;
        var builder = CreateBuilder(fixture);
        Assert.AreEqual(0, builder.SetWaffling(0, new System.Numerics.Matrix3x2(0.25f, 0, 0, 0.25f, 0.25f, 0.25f),
            new(0.25f, 0.25f, 0.5f, 0.5f), Direct3D9WaffleMode.Enabled));
        builder.BeginBuilding();
        builder.AddIndexedTriangleVertices([Vertex(0, 0), Vertex(1, 0), Vertex(0, 1)], [0, 1, 2]);
        builder.AddTriangleListVertices(Vertex(0, 0), Vertex(1, 0), Vertex(0, 1));
        builder.AddTriangleStripVertices(Vertex(0, 0), Vertex(0, 0), Vertex(0, 1), Vertex(1, 0), Vertex(1, 1), Vertex(1, 1));
        builder.AddLineListVertices(Vertex(0, 0), Vertex(1, 0));

        int result = builder.FlushReset();

        Assert.AreEqual(
            (0,
             "IndexedTriangleList,TriangleList,TriangleStrip,LineList",
             "TriangleList:3,TriangleStrip:6,LineList:2"),
            (result,
             string.Join(',', batches.Select(batch => batch.Kind)),
             string.Join(',', batches.Skip(1).Select(item => $"{item.Kind}:{item.Vertices.Length}"))));
        Assert.AreEqual(0f, batches[0].Vertices.Span[0].GetTextureCoordinate(0).X);
        foreach (var batch in batches.Skip(1))
            foreach (var vertex in batch.Vertices.Span)
                Assert.AreEqual(0.25f, vertex.GetTextureCoordinate(0).X);
    }

    [TestMethod]
    public void WhenPrecomputedIndexedGeometryIsUsedThenPositionIsTransformedAndIndicesAreNarrowed()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        var batches = fixture.Batches;
        Direct3D9ExpandedVertexConverter converter = CreateConverter();
        converter.SetPositionTransform(new System.Numerics.Matrix3x2(2, 0, 0, 3, 5, 7));
        Direct3D9VertexBufferBuilder builder = new(converter, fixture.Draw, null);
        builder.BeginBuilding();
        builder.SetPrecomputedIndexedTriangles([Vertex(1, 2), Vertex(2, 2), Vertex(1, 3)], [0, 1, 2]);

        int result = builder.FlushReset();

        Direct3D9BuilderDrawBatch batch = batches.Single();
        Assert.AreEqual(
            (0, Direct3D9BuilderPrimitiveKind.IndexedTriangleList, 7f, 13f, "0,1,2"),
            (result, batch.Kind, batch.Vertices.Span[0].X, batch.Vertices.Span[0].Y, string.Join(',', batch.Indices.ToArray())));
    }

    [TestMethod]
    public unsafe void WhenPipelineRealizationFailsThenNoDrawOccursAndFlushResetStillClearsState()
    {
        using var device = new Direct3D9Device(null, null, 0, Silk.NET.Direct3D9.Devtype.Hal, 0, default,
            recordSuccessfulPresent: static () => 0,
            setTexture: static (_, _) => Direct3D9Factory.InvalidCallHResult);
        var draw = new Direct3D9ProductionVertexDraw(device);
        using var owner = new Direct3D9VertexPipelineOwner(draw, Direct3D9VertexFormatAttribute.Xy,
            Direct3D9VertexFormatAttribute.Xyz | Direct3D9VertexFormatAttribute.Diffuse, Direct3D9VertexFormatAttribute.Diffuse);
        using var color = new Direct3D9ConstantColorSource(new MilColorF(1, 1, 0, 0));
        var initializer = new Direct3D9ProductionPipelineInitializer([color.PipelineColorSource], owner,
            new(device, color.PipelineColorSource, MilCompositingMode.SourceOver, true), mappings: []);
        using Direct3D9PathGeometryGenerator geometry = new(static _ => throw new AssertFailedException(), static () => { });
        Assert.AreEqual(0, initializer.Initialize(geometry, null, true, out var pipeline));
        var builder = owner.Builder!;
        builder.BeginBuilding();
        builder.AddTriangleListVertices(Vertex(0, 0), Vertex(1, 0), Vertex(0, 1));

        int result = builder.FlushReset();

        pipeline!.ReleaseExpensiveResources();
        Assert.AreEqual((Direct3D9Factory.InvalidCallHResult, false, true, true), (result, draw.SubmissionAttempted, builder.IsEmpty, builder.HasFlushed));
    }

    [TestMethod]
    public void WhenDrawFailsThenFirstFailureIsReturnedAndFlushResetStillClearsState()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([], failAtDraw: 2);
        var builder = CreateBuilder(fixture);
        builder.BeginBuilding();
        builder.AddTriangleListVertices(Vertex(0, 0), Vertex(1, 0), Vertex(0, 1));
        builder.AddLineListVertices(Vertex(0, 0), Vertex(1, 0));

        int result = builder.FlushReset();

        Assert.AreEqual((Direct3D9Factory.InvalidCallHResult, 2, true), (result, fixture.Batches.Count, builder.IsEmpty));
    }

    [TestMethod]
    public void WhenTryingToReturnBufferAfterPriorResetFlushThenNoBufferIsReturned()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        var builder = CreateBuilder(fixture);
        builder.BeginBuilding();
        builder.AddTriangleListVertices(Vertex(0, 0), Vertex(1, 0), Vertex(0, 1));
        int resetResult = builder.FlushReset();

        int result = builder.FlushTryGetVertexBuffer(out Direct3D9VertexBufferBuilder? returned);

        Assert.AreEqual((0, 0, true), (resetResult, result, returned is null));
    }

    [TestMethod]
    public void WhenBufferIsReturnedBeforeAnyResetFlushThenBuilderCanBeReusedAfterBeginBuilding()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        var batches = fixture.Batches;
        var builder = CreateBuilder(fixture);
        builder.BeginBuilding();
        builder.AddLineListVertices(Vertex(0, 0), Vertex(1, 0));
        int first = builder.FlushTryGetVertexBuffer(out Direct3D9VertexBufferBuilder? returned);
        builder.BeginBuilding();
        builder.AddTriangleListVertices(Vertex(0, 0), Vertex(1, 0), Vertex(0, 1));

        int second = builder.FlushReset();

        Assert.AreEqual((0, true, 0, 2, true), (first, ReferenceEquals(builder, returned), second, batches.Count, builder.IsEmpty));
    }

    [TestMethod]
    public void WhenEndBuildingIsRepeatedThenOutsideGeometryIsNotDuplicated()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        var builder = CreateBuilder(fixture);
        builder.SetOutsideBounds(new Direct3D9SurfaceRect(0, 0, 2, 2), needInsideGeometry: true);
        builder.BeginBuilding();

        int first = builder.EndBuilding();
        int second = builder.EndBuilding();
        int flush = builder.FlushTryGetVertexBuffer(out _);

        Assert.AreEqual((0, 0, 0), (first, second, flush));
    }

    private static Direct3D9VertexBufferBuilder CreateBuilder(Direct3D9ProductionPipelineFixture fixture) =>
        new(CreateConverter(), fixture.Draw, null);

    private static Direct3D9ExpandedVertexConverter CreateConverter()
    {
        Assert.AreEqual(0, Direct3D9ExpandedVertexConverter.Create(
            Direct3D9VertexFormatAttribute.Xy | Direct3D9VertexFormatAttribute.Diffuse,
            Direct3D9VertexFormatAttribute.Xyz | Direct3D9VertexFormatAttribute.Diffuse,
            Direct3D9VertexFormatAttribute.Diffuse,
            out Direct3D9ExpandedVertexConverter? converter));
        Assert.AreEqual(0, converter!.SetZMapping(0.5f));
        Assert.AreEqual(0, converter.FinalizeMappings());
        return converter;
    }

    private static Direct3D9ExpandedVertex Vertex(float x, float y, float alpha = 1) => new()
    {
        X = x,
        Y = y,
        Diffuse = BitConverter.SingleToUInt32Bits(alpha),
    };
}
