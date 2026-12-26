using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class Direct3D9SoftwarePixelBufferTests
{
    [TestMethod]
    public void WhenLockConflictsThenOriginalOwnerCanUnlockAndRetry()
    {
        Direct3D9SoftwarePixelBuffer buffer = new(new byte[16], 8);
        Assert.AreEqual(0, buffer.Lock());
        Assert.AreEqual(Direct3D9Factory.WgxInvalidCallHResult, buffer.Lock());
        Assert.IsTrue(buffer.IsLocked);
        buffer.Unlock();
        Assert.AreEqual(0, buffer.Lock());
        buffer.Unlock();
        Assert.IsFalse(buffer.IsLocked);
    }
}
