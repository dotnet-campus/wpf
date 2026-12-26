using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class Direct3D9TextureStateTests
{
    [TestMethod]
    public void WhenClearingTexturesThenEveryValidTextureBlendStageIsClearedInOrder()
    {
        using Direct3D9StateTestDevice test = new();
        int result = Direct3D9TextureState.ClearTextures(4, test.Device);
        var stages = test.Textures;

        Assert.AreEqual(0, result);
        CollectionAssert.AreEqual(new uint[] { 0, 1, 2, 3 }, stages);
    }

    [TestMethod]
    public void WhenClearingTextureFailsThenFirstFailureIsReturnedAndLaterStagesAreSkipped()
    {
        using Direct3D9StateTestDevice test = new() { FailAt = "texture-2" };
        int result = Direct3D9TextureState.ClearTextures(5, test.Device);
        var stages = test.Textures;

        Assert.AreEqual(Direct3D9Factory.GenericFailureHResult, result);
        CollectionAssert.AreEqual(new uint[] { 0, 1, 2 }, stages);
    }
}
