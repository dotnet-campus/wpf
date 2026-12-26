using Silk.NET.Direct3D9;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class Direct3D9Level1DeviceTestTests
{
    [TestMethod]
    public void WhenLevel1RunsAfterDefaultStateThenCachedBindingsAreNotClearedAgain()
    {
        using Direct3D9StateTestDevice test = new(CreateSupportedCapabilities());
        Assert.AreEqual(0, Direct3D9DefaultState.Initialize(test.Device));
        test.Calls.Clear();
        test.FailAt = "sampler-0";

        int result = test.Device.TestLevel1Device();

        Assert.AreEqual(Direct3D9Factory.GenericFailureHResult, result);
        Assert.AreEqual("sampler-0", test.Calls[^1]);
        CollectionAssert.Contains(test.Calls, "vertex-shader");
        CollectionAssert.DoesNotContain(test.Calls, "pixel-shader");
        CollectionAssert.DoesNotContain(test.Calls, "texture-0");
    }

    [TestMethod]
    public void WhenCapabilityCheckFailsThenRenderStateIsNotSet()
    {
        using Direct3D9StateTestDevice test = new(CreateSupportedCapabilities(1));
        Assert.AreEqual(Direct3D9Factory.GenericFailureHResult, test.Device.TestLevel1Device());
        Assert.AreEqual(0, test.Calls.Count);
    }

    [TestMethod]
    public void WhenCapabilitiesAreSupportedThenAlphaSolidBrushStatesAreSetInOrder()
    {
        using Direct3D9StateTestDevice test = new(CreateSupportedCapabilities());
        Assert.AreEqual(0, test.Device.SetAlphaSolidBrushState());
        CollectionAssert.AreEqual(new[] { Renderstatetype.Alphablendenable.ToString(), Renderstatetype.Srcblend.ToString(),
            Renderstatetype.Destblend.ToString(), "pixel-shader", "vertex-shader", $"{Texturestagestatetype.Colorop}-0",
            $"{Texturestagestatetype.Colorarg1}-0", $"{Texturestagestatetype.Colorarg2}-0", $"{Texturestagestatetype.Alphaop}-0",
            $"{Texturestagestatetype.Alphaarg1}-0", $"{Texturestagestatetype.Alphaarg2}-0", "texture-0", $"{Texturestagestatetype.Colorop}-1" }, test.Calls);
        CollectionAssert.AreEqual(new uint[] { 1, (uint) Blend.One, (uint) Blend.Invsrcalpha, (uint) Textureop.Selectarg1,
            D3D9.TADiffuse, D3D9.TACurrent, (uint) Textureop.Selectarg1, D3D9.TADiffuse, D3D9.TACurrent,
            (uint) Textureop.Disable }, test.States.Select(s => s.Value).ToArray());
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    [DataRow(6)]
    [DataRow(7)]
    [DataRow(8)]
    [DataRow(9)]
    [DataRow(10)]
    [DataRow(11)]
    [DataRow(12)]
    [DataRow(13)]
    public void WhenAlphaSolidBrushCallFailsThenLevel1StopsAtOriginalFailure(int call)
    {
        using Direct3D9StateTestDevice test = new(CreateSupportedCapabilities())
            { FailAtCall = call, Failure = Direct3D9Factory.InvalidCallHResult };
        Assert.AreEqual(Direct3D9Factory.InvalidCallHResult, test.Device.TestLevel1Device());
        Assert.AreEqual(call, test.Calls.Count);
    }

    [TestMethod]
    public void WhenDisableTextureStageEqualsMaximumThenDeviceStateIsNotSet()
    {
        using Direct3D9StateTestDevice test = new(CreateSupportedCapabilities(1));
        Assert.AreEqual(0, test.Device.DisableTextureStage(1));
        Assert.AreEqual(0, test.Calls.Count);
    }

    [TestMethod]
    public void WhenDisableTextureStageIsBelowMaximumThenColorOperationIsDisabled()
    {
        using Direct3D9StateTestDevice test = new(CreateSupportedCapabilities(2));
        Assert.AreEqual(0, test.Device.DisableTextureStage(1));
        Assert.AreEqual(($"{Texturestagestatetype.Colorop}-1", (uint) Textureop.Disable), test.States.Single());
    }

    public static IEnumerable<object[]> TextureCases()
    {
        foreach (int masks in new[] { 0, 1 })
        foreach (int argument in new[] { 0, 1, 2 })
        foreach (int filter in new[] { 0, 1, 4 })
        for (int failure = 0; failure <= 16 + 10 * masks; failure++)
            yield return [masks, argument, filter, failure];
    }

    [TestMethod]
    [DynamicData(nameof(TextureCases))]
    public void WhenTextureStateIsSetThenNativeArgumentsOrderAndFirstFailureArePreserved(int masks, int argument, int filter, int failure)
    {
        using Direct3D9StateTestDevice test = new(CreateSupportedCapabilities())
            { FailAtCall = failure, Failure = Direct3D9Factory.InvalidCallHResult };
        uint sample = (uint) (filter == 0 ? Texturefiltertype.Point : Texturefiltertype.Linear);
        uint mip = (uint) (filter == 4 ? Texturefiltertype.Linear : Texturefiltertype.None);
        List<(string, uint)> expected =
        [
            ($"{Samplerstatetype.Magfilter}-0", sample), ($"{Samplerstatetype.Minfilter}-0", sample), ($"{Samplerstatetype.Mipfilter}-0", mip),
            (Renderstatetype.Alphablendenable.ToString(), 1), (Renderstatetype.Srcblend.ToString(), (uint) Blend.One),
            (Renderstatetype.Destblend.ToString(), (uint) Blend.Invsrcalpha),
            ($"{Texturestagestatetype.Colorop}-0", (uint) (argument == 0 ? Textureop.Selectarg1 : Textureop.Modulate)),
            ($"{Texturestagestatetype.Colorarg1}-0", D3D9.TATexture), ($"{Texturestagestatetype.Colorarg2}-0", (uint) (argument == 2 ? D3D9.TASpecular : D3D9.TACurrent)),
            ($"{Texturestagestatetype.Alphaop}-0", (uint) Textureop.Selectarg1), ($"{Texturestagestatetype.Alphaarg1}-0", D3D9.TATexture),
            ($"{Texturestagestatetype.Alphaarg2}-0", D3D9.TACurrent), ($"{Texturestagestatetype.Texturetransformflags}-0", 0)
        ];
        if (masks == 1) expected.AddRange([
            ($"{Samplerstatetype.Magfilter}-1", sample), ($"{Samplerstatetype.Minfilter}-1", sample), ($"{Samplerstatetype.Mipfilter}-1", mip),
            ($"{Texturestagestatetype.Colorop}-1", (uint) Textureop.Modulate), ($"{Texturestagestatetype.Colorarg1}-1", D3D9.TATexture | D3D9.TAAlphareplicate),
            ($"{Texturestagestatetype.Colorarg2}-1", D3D9.TACurrent), ($"{Texturestagestatetype.Alphaop}-1", (uint) Textureop.Modulate),
            ($"{Texturestagestatetype.Alphaarg1}-1", D3D9.TATexture), ($"{Texturestagestatetype.Alphaarg2}-1", D3D9.TACurrent),
            ($"{Texturestagestatetype.Texturetransformflags}-1", 0)]);
        expected.Add(($"{Texturestagestatetype.Colorop}-{masks + 1}", (uint) Textureop.Disable));

        int result = test.Device.SetTextureState(Direct3D9TextureBlendMode.Default, (Direct3D9TextureBlendArgument) argument,
            (MilBitmapInterpolationMode) filter, (uint) masks);

        int count = failure == 0 ? expected.Count + 2 : failure;
        Assert.AreEqual(failure == 0 ? 0 : Direct3D9Factory.InvalidCallHResult, result);
        Assert.AreEqual(count, test.Calls.Count);
        CollectionAssert.AreEqual(new[] { "pixel-shader", "vertex-shader" }.Take(count).ToArray(), test.Calls.Take(2).ToArray());
        CollectionAssert.AreEqual(expected.Take(count - 2).ToArray(), test.States);
    }

    [TestMethod]
    public void WhenTextureStatesAreTestedThenNoneModesPrecedeDiffuseAndSpecularModes()
    {
        using Direct3D9StateTestDevice test = new(CreateSupportedCapabilities(2));
        Assert.AreEqual(0, test.Device.TestLevel1Device());
        CollectionAssert.AreEqual(new uint[] { 2, 4, 2, 4 }, test.States.Where(s => s.State == $"{Texturestagestatetype.Colorop}-0").Select(s => s.Value).ToArray());
        CollectionAssert.AreEqual(new uint[] { D3D9.TACurrent, D3D9.TASpecular, D3D9.TACurrent, D3D9.TASpecular },
            test.States.Where(s => s.State == $"{Texturestagestatetype.Colorarg2}-0").Select(s => s.Value).ToArray());
        CollectionAssert.AreEqual(Enumerable.Repeat(new uint[] { 1, 1, 0, 2, 2, 2 }, 6).SelectMany(v => v).ToArray(),
            test.States.Where(s => s.State.EndsWith("filter-0", StringComparison.Ordinal)).Select(s => s.Value).ToArray());
        CollectionAssert.AreEqual(Enumerable.Repeat(new uint[] { 1, 1, 0, 2, 2, 2 }, 3).SelectMany(v => v).ToArray(),
            test.States.Where(s => s.State.EndsWith("filter-1", StringComparison.Ordinal)).Select(s => s.Value).ToArray());
    }

    private static Caps9 CreateSupportedCapabilities(uint stages = 3) => new(
        deviceType: Devtype.Hal,
        primitiveMiscCaps: D3D9.PmisccapsColorwriteenable,
        srcBlendCaps: D3D9.PblendcapsZero | D3D9.PblendcapsOne | D3D9.PblendcapsSrcalpha | D3D9.PblendcapsInvdestalpha,
        destBlendCaps: D3D9.PblendcapsZero | D3D9.PblendcapsOne | D3D9.PblendcapsInvsrccolor | D3D9.PblendcapsInvsrcalpha,
        maxTextureBlendStages: stages,
        maxSimultaneousTextures: 2);
}
