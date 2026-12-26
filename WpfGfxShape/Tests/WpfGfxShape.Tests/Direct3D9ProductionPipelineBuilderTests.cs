using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class Direct3D9ProductionPipelineBuilderTests
{
    [TestMethod]
    public void WhenFixedFunctionPipelineBuildsThenNativeOperationOrderMappingsAndDrawAreShared()
    {
        List<string> calls = [];
        Direct3D9ConstantColorSource constant = new(new MilColorF(0.5f, 1, 0, 0));
        using var fixture = new Direct3D9ProductionPipelineFixture(calls);
        using var owner = CreateOwner(fixture);
        using var items = new Direct3D9FixedFunctionPipelineItemBuilder();
        Direct3D9PipelineOperationSender sender = new(
            () => { calls.Add("Effects"); return 0; },
            () => { calls.Add("GeometryModifiers"); return 0; },
            () => { calls.Add("Lighting"); return 0; },
            () => { calls.Add("Clip"); return 0; },
            items.SetConstant, items.SetTexture);
        int buildResult = sender.SendPipelineOperations(constant.PrimaryColorSource);
        Assert.AreEqual(0, buildResult);
        var initializer = Direct3D9ProductionPipelineInitializer.CreateFixedFunction(
            items.DetachItems(), owner, fixture.State(constant.PipelineColorSource));
        using Direct3D9PathGeometryGenerator geometry = new(builder =>
        {
            calls.Add("Geometry");
            builder.AddTriangleListVertices(Vertex(0, 0), Vertex(1, 0), Vertex(0, 1));
            return 0;
        }, static () => { });
        int initializeResult = initializer.Initialize(geometry, null, true, out Direct3D9Pipeline? pipeline);
        int executeResult = pipeline!.Execute();
        pipeline.ReleaseExpensiveResources();
        Assert.AreEqual(0x80800000u, fixture.Batches.Single().Vertices.Span[0].Diffuse);

        Assert.AreEqual(
            (0, 0, 0, "Effects|GeometryModifiers|Lighting|Clip|Geometry|State|Draw:TriangleList:3"),
            (buildResult, initializeResult, executeResult, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenShaderOperationFailsThenLaterOperationsAreSkippedAndOwnedResourcesReleaseInReverseOrder()
    {
        List<string> calls = [];
        Direct3D9ConstantColorSource first = new(new MilColorF(1, 1, 0, 0));
        Direct3D9ConstantAlphaScalableColorSource second = new(0.5f);
        int result;
        using (var builder = new Direct3D9ShaderPipelineItemBuilder())
        {
            Direct3D9PipelineOperationSender sender = new(
                () =>
                {
                    Assert.AreEqual(0, second.PipelineColorSource.Realize());
                    Assert.AreEqual(0, builder.MultiplyConstantAlpha(second));
                    return Direct3D9Factory.InvalidCallHResult;
                },
                () => { calls.Add("GeometryModifiers"); return 0; },
                () => { calls.Add("Lighting"); return 0; },
                () => { calls.Add("Clip"); return 0; },
                builder.SetConstant, builder.SetTexture);
            result = sender.SendPipelineOperations(first.PrimaryColorSource);
        }

        Assert.AreEqual(Direct3D9Factory.InvalidCallHResult, result);
        Assert.AreEqual(0, calls.Count);
        Assert.ThrowsExactly<ObjectDisposedException>(() => second.GetColor());
        Assert.ThrowsExactly<ObjectDisposedException>(() => first.PipelineColorSource.Realize());
    }

    [TestMethod]
    public void WhenBorrowedTextureMappingFailsThenNoPipelineIsReturnedAndSourceRemainsUsable()
    {
        using var fixture = new Direct3D9ProductionPipelineFixture([]);
        using var owner = CreateOwner(fixture);
        using var color = new Direct3D9ConstantColorSource(new MilColorF(1, 1, 0, 0));
        var source = color.PipelineColorSource;
        Assert.AreEqual(0, Direct3D9ProductionPipelineBuilder.BuildFixedFunction(
            source, owner, fixture.State(source), out var initializer));

        using Direct3D9PathGeometryGenerator geometry = new(static _ => throw new AssertFailedException(), static () => { });
        int result = initializer!.Initialize(geometry, null, true, out var pipeline);

        Assert.AreEqual(Direct3D9Factory.UnsupportedOperationHResult, result);
        Assert.IsNull(pipeline);
        Assert.IsNull(owner.Builder);
        Assert.AreEqual(0, source.Realize());
    }

    private static Direct3D9VertexPipelineOwner CreateOwner(Direct3D9ProductionPipelineFixture fixture) => new(
        fixture.Draw, Direct3D9VertexFormatAttribute.Xy,
        Direct3D9VertexFormatAttribute.Xyz | Direct3D9VertexFormatAttribute.Diffuse,
        Direct3D9VertexFormatAttribute.None);

    private static Direct3D9ExpandedVertex Vertex(float x, float y) => new()
    {
        X = x,
        Y = y,
    };
}
