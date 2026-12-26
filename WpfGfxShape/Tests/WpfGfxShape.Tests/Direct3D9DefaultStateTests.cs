using System.Numerics;
using Silk.NET.Direct3D9;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class Direct3D9DefaultStateTests
{
    [TestMethod]
    public void WhenInitializingDefaultStateThenNativeStateGroupsAreInitializedInOrder()
    {
        using Direct3D9StateTestDevice test = new(new Caps9 { MaxTextureBlendStages = 8, MaxStreams = 3 });

        int result = Direct3D9DefaultState.Initialize(test.Device);

        Assert.AreEqual(0, result);
        Assert.AreEqual(Renderstatetype.Zenable.ToString(), test.Calls[0]);
        string[] groups =
        [
            $"{Texturestagestatetype.Colorop}-0", "sampler-0", $"{Texturestagestatetype.Texcoordindex}-0",
            $"{Texturestagestatetype.Texturetransformflags}-0", "transform-256", "material", "texture-0", "pixel-shader"
        ];
        CollectionAssert.AreEqual(groups, test.Calls.Where(groups.Contains).ToArray());
        Assert.IsTrue(test.Transforms.All(item => item.Matrix == Matrix4x4.Identity));
        CollectionAssert.AreEqual(new[] { "pixel-shader", "stream-0", "stream-1", "stream-2", "indices" }, test.Calls[^5..]);
        Assert.IsTrue(test.ClipSetAtIndices);
        Assert.IsFalse(test.Device.IsClipSet);
    }

    [TestMethod]
    public void WhenRenderStateInitializationFailsThenLaterStateGroupsAreSkipped() =>
        AssertStopsAt(Renderstatetype.Zenable.ToString());

    [TestMethod]
    public void WhenTextureStageInitializationFailsThenSamplerStateIsSkipped() =>
        AssertStopsAt($"{Texturestagestatetype.Colorop}-2");

    [TestMethod]
    public void WhenTextureTransformFlagsFailThenTransformsAreSkipped() =>
        AssertStopsAt($"{Texturestagestatetype.Texturetransformflags}-0");

    [TestMethod]
    public void WhenTransformInitializationFailsThenMaterialIsSkipped() => AssertStopsAt("transform-256");

    [TestMethod]
    public void WhenMaterialInitializationFailsThenTexturesAreNotCleared() => AssertStopsAt("material");

    [TestMethod]
    public void WhenTextureClearFailsThenPixelShaderIsNotCleared() => AssertStopsAt("texture-0");

    [TestMethod]
    public void WhenPixelShaderClearFailsThenStreamsAreNotCleared() => AssertStopsAt("pixel-shader");

    [TestMethod]
    public void WhenMaximumStreamsIsOneThenOnlyPrimaryStreamIsCleared()
    {
        using Direct3D9StateTestDevice test = new(new Caps9 { MaxStreams = 1 });
        Assert.AreEqual(0, Direct3D9DefaultState.Initialize(test.Device));
        CollectionAssert.AreEqual(new uint[] { 0 }, test.Streams);
    }

    [TestMethod]
    [DataRow(0u, new uint[0])]
    [DataRow(1u, new uint[0])]
    [DataRow(4u, new uint[] { 1, 2, 3 })]
    [DataRow(uint.MaxValue, new uint[] { 1, 2, 3 })]
    public void WhenMaximumStreamsIsConsumedThenValueIsNotNormalized(uint maximumStreams, uint[] expectedAdditionalStreams)
    {
        using Direct3D9StateTestDevice test = new(new Caps9 { MaxStreams = maximumStreams }) { FailAt = "stream-3" };
        int result = Direct3D9DefaultState.Initialize(test.Device);
        Assert.AreEqual(maximumStreams > 3 ? Direct3D9Factory.GenericFailureHResult : 0, result);
        CollectionAssert.AreEqual(expectedAdditionalStreams.Prepend(0u).ToArray(), test.Streams);
    }

    [TestMethod]
    [DataRow(0u, 0u)]
    [DataRow(3u, 3u)]
    [DataRow(8u, 8u)]
    [DataRow(9u, 8u)]
    [DataRow(uint.MaxValue, 8u)]
    public void WhenTextureBlendStageCountIsConsumedThenOnlyTheCallerAppliesTheFixedLimit(
        uint maximumTextureBlendStages, uint expectedConsumedStages)
    {
        using Direct3D9StateTestDevice test = new(new Caps9 { MaxTextureBlendStages = maximumTextureBlendStages });
        Assert.AreEqual(0, Direct3D9DefaultState.Initialize(test.Device));
        CollectionAssert.AreEqual(Enumerable.Range(0, (int) expectedConsumedStages).Select(i => (uint) i).ToArray(), test.Samplers);
        CollectionAssert.AreEqual(test.Samplers, test.Textures);
    }

    [TestMethod]
    public void WhenPrimaryStreamClearFailsThenLaterStreamStateAndCacheResetAreSkipped() => AssertStopsAt("stream-0");

    [TestMethod]
    public void WhenAdditionalStreamClearFailsThenLaterStreamStateAndCacheResetAreSkipped()
    {
        using Direct3D9StateTestDevice test = new(new Caps9 { MaxStreams = 4 }) { FailAt = "stream-2" };
        Assert.AreEqual(Direct3D9Factory.GenericFailureHResult, Direct3D9DefaultState.Initialize(test.Device));
        CollectionAssert.AreEqual(new uint[] { 0, 1, 2 }, test.Streams);
        CollectionAssert.DoesNotContain(test.Calls, "indices");
        Assert.IsTrue(test.Device.IsClipSet);
    }

    [TestMethod]
    public void WhenIndicesClearFailsThenItsHResultIsReturned() => AssertStopsAt("indices");

    [TestMethod]
    public void WhenIndicesClearFailsThenScissorAndClipCacheIsNotReset()
    {
        using Direct3D9StateTestDevice test = new(new Caps9 { MaxStreams = 1 }) { FailAt = "indices" };
        Assert.AreEqual(Direct3D9Factory.GenericFailureHResult, Direct3D9DefaultState.Initialize(test.Device));
        Assert.IsTrue(test.Device.IsClipSet);
    }

    [TestMethod]
    public void WhenDefaultStateInitializationIsRetriedThenSuccessfulAndFailedStatesAreForcedAgain()
    {
        using Direct3D9StateTestDevice test = new() { FailAt = Renderstatetype.Zwriteenable.ToString() };
        Direct3D9Device device = test.Device;
        int firstResult = Direct3D9DefaultState.Initialize(device);
        int knownResult = device.GetRenderState(Renderstatetype.Zenable, out uint knownValue);
        int unknownResult = device.GetRenderState(Renderstatetype.Zwriteenable, out uint unknownValue);
        test.FailAt = null;
        int secondResult = Direct3D9DefaultState.Initialize(device);

        Assert.AreEqual(
            (Direct3D9Factory.GenericFailureHResult, 0, 0u, Direct3D9Factory.GenericFailureHResult, 0u, 0, 2, 2, 8),
            (firstResult, knownResult, knownValue, unknownResult, unknownValue, secondResult,
                test.Calls.Count(c => c == Renderstatetype.Zenable.ToString()),
                test.Calls.Count(c => c == Renderstatetype.Zwriteenable.ToString()),
                test.Calls.Count(c => c.StartsWith($"{Texturestagestatetype.Colorop}-", StringComparison.Ordinal))));
    }

    [TestMethod]
    public void WhenDefaultStateInitializationIsRetriedAfterMaterialFailureThenTransformsAreForcedAgain()
    {
        using Direct3D9StateTestDevice test = new() { FailAt = "material" };
        Direct3D9Device device = test.Device;
        int firstResult = Direct3D9DefaultState.Initialize(device);
        int worldResult = device.GetTransform((Transformstatetype) 256, out Matrix4x4 world);
        int viewResult = device.GetTransform(Transformstatetype.View, out Matrix4x4 view);
        int projectionResult = device.GetTransform(Transformstatetype.Projection, out Matrix4x4 projection);
        test.FailAt = null;
        int secondResult = Direct3D9DefaultState.Initialize(device);

        Assert.AreEqual(
            (Direct3D9Factory.GenericFailureHResult, 0, Matrix4x4.Identity, 0, Matrix4x4.Identity, 0, Matrix4x4.Identity, 0, 2),
            (firstResult, worldResult, world, viewResult, view, projectionResult, projection, secondResult,
                test.Calls.Count(c => c == "material")));
        Transformstatetype[] states = [(Transformstatetype) 256, Transformstatetype.View, Transformstatetype.Projection];
        CollectionAssert.AreEqual(states.Concat(states).ToArray(), test.Transforms.Select(t => t.State).ToArray());
    }

    [TestMethod]
    public void WhenIdentityTransformReturnsNonzeroSuccessThenDefaultMaterialStillRuns()
    {
        using Direct3D9StateTestDevice test = new() { Success = 1 };
        Assert.AreEqual(0, Direct3D9DefaultState.Initialize(test.Device));
        CollectionAssert.AreEqual(new[] { "transform-256", "transform-2", "transform-3", "material" },
            test.Calls.GetRange(test.Calls.IndexOf("transform-256"), 4));
    }

    [TestMethod]
    public void WhenDefaultStateTailReturnsNonzeroSuccessThenEveryLaterGroupStillRunsInOrder()
    {
        using Direct3D9StateTestDevice test = new(new Caps9 { MaxTextureBlendStages = 2, MaxStreams = 3 }) { Success = 2 };
        Assert.AreEqual(0, Direct3D9DefaultState.Initialize(test.Device));
        CollectionAssert.AreEqual(new[] { "texture-0", "texture-1", "pixel-shader", "stream-0", "stream-1", "stream-2", "indices" },
            test.Calls[^7..]);
        Assert.IsTrue(test.ClipSetAtIndices);
        Assert.IsFalse(test.Device.IsClipSet);
    }

    [TestMethod]
    public unsafe void WhenDefaultStateTailIsRetriedThenCachedTailStatesAreForcedAgain()
    {
        using Direct3D9StateTestDevice test = new(new Caps9 { MaxTextureBlendStages = 2, MaxStreams = 1 });
        Direct3D9Device device = test.Device;
        int firstResult = Direct3D9DefaultState.Initialize(device);
        int cachedTextureResult = device.SetD3DTexture(0, null);
        int cachedPixelShaderResult = device.SetPixelShader(null);
        int cachedStreamResult = device.SetStreamSource(0, null, 0, 0);
        int secondResult = Direct3D9DefaultState.Initialize(device);

        Assert.AreEqual((0, 0, 0, 0, 0),
            (firstResult, cachedTextureResult, cachedPixelShaderResult, cachedStreamResult, secondResult));
        string[] tail = ["texture-0", "texture-1", "pixel-shader", "stream-0", "indices"];
        CollectionAssert.AreEqual(tail.Concat(tail).ToArray(), test.Calls.Where(tail.Contains).ToArray());
    }

    private static void AssertStopsAt(string failure)
    {
        using Direct3D9StateTestDevice test = new(new Caps9 { MaxTextureBlendStages = 8, MaxStreams = 4 }) { FailAt = failure };
        Assert.AreEqual(Direct3D9Factory.GenericFailureHResult, Direct3D9DefaultState.Initialize(test.Device));
        Assert.AreEqual(failure, test.Calls[^1]);
        Assert.IsTrue(test.Device.IsClipSet);
    }
}
