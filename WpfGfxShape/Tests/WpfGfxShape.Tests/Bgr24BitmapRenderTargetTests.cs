using System.Reflection;
using WpfGfxShape.Abi;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed unsafe class Bgr24BitmapRenderTargetTests
{
    [TestMethod]
    [DataRow(1f, 1f)]
    [DataRow(0.21586f, 0.002f)]
    public void WhenExistingBgr24TargetIsDrawnThenReadbackKeepsClipAndOpaqueComposition(float greenChannel, float alpha)
    {
        nint factory = 0, bitmap = 0, target = 0, view = 0, source = 0, sourceLock = 0;
        try
        {
            var createFactory = (delegate* unmanaged[Stdcall]<nint*, uint, int>)Export("CreateFactory");
            var getBitmap = (delegate* unmanaged[Stdcall]<nint, nint*, int>)Export("GetBitmap");
            Assert.AreEqual(0, createFactory(&factory, 0x200184C0));
            Assert.AreEqual(0, SoftwareBitmap.Create(2, 2, 96, 96, new("6fddc324-4e03-4bfe-b185-3d77768dc90c"), out bitmap));
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, nint, nint*, int>)(*(void***)factory)[6])(factory, bitmap, &target));
            Direct3D9Factory.Release(bitmap); bitmap = 0;
            Assert.AreEqual(0, getBitmap(target, &view));
            float* green = stackalloc float[] { 0, greenChannel, 0, alpha };
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, float*, nint, int>)(*(void***)target)[4])(target, green, 0));

            Assert.AreEqual(0, SoftwareBitmap.Create(1, 1, 96, 96, new("6fddc324-4e03-4bfe-b185-3d77768dc910"), out source));
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, nint, uint, nint*, int>)(*(void***)source)[8])(source, 0, 2, &sourceLock));
            uint size;
            uint* sample;
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, uint*, uint**, int>)(*(void***)sourceLock)[5])(sourceLock, &size, &sample));
            *sample = 0x80400080;
            Direct3D9Factory.Release(sourceLock); sourceLock = 0;

            var context = new SoftwareImageDrawingContext(GeneratedImageTransform.Identity, new Direct3D9SurfaceRect(1, 1, 2, 2), 1, MilCompositingMode.SourceCopy);
            Assert.AreEqual(0, SoftwareImageRenderSession.Open(target, 2, 2, out var session));
            Assert.IsNotNull(session);
            using (session)
            {
                Assert.AreEqual(0, session.Draw(source, new(0, 0, 2, 2), false, context));
                Assert.AreEqual(0, session.Draw(source, new(0, 0, 2, 2), false, context with { CompositingMode = MilCompositingMode.SourceOver }));
            }

            Direct3D9Factory.Release(target); target = 0;
            byte* pixels = stackalloc byte[12];
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, nint, uint, uint, byte*, int>)(*(void***)view)[7])(view, 0, 6, 12, pixels));
            CollectionAssert.AreEqual(new byte[] { 0, 255, 0, 0, 255, 0, 0, 255, 0, 255, 0, 127 }, new Span<byte>(pixels, 12).ToArray());
        }
        finally
        {
            Direct3D9Factory.Release(sourceLock);
            Direct3D9Factory.Release(source);
            Direct3D9Factory.Release(view);
            Direct3D9Factory.Release(target);
            Direct3D9Factory.Release(bitmap);
            Direct3D9Factory.Release(factory);
        }
    }

    private static nint Export(string name) => typeof(BitmapRenderTargetExports)
        .GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic)!.MethodHandle.GetFunctionPointer();
}
