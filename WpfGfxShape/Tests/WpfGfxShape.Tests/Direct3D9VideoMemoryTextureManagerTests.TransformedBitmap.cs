using System.Numerics;
using System.Runtime.InteropServices;
using Silk.NET.Direct3D9;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

public sealed unsafe partial class Direct3D9VideoMemoryTextureManagerTests
{
    [TestMethod]
    [DataRow(0x0c, 0u, 16d, 8d, 16u, 8u, false)]
    [DataRow(0x0f, 1u, 7d, 3d, 16u, 8u, true)]
    [DataRow(0x10, 2u, 7d, 3d, 8u, 4u, true)]
    [DataRow(0x0c, 2u, 7d, 3d, 8u, 4u, false)]
    [DataRow(0x10, 2u, 11.32d, 8d, 16u, 8u, true)]
    [DataRow(0x10, 2u, 11.30d, 8d, 12u, 8u, true)]
    [DataRow(0x10, 3u, 7d, 3d, 16u, 8u, true)]
    public void WhenOrdinaryBitmapNeedsTransformationThenDeviceUploadsInRealizationCoordinates(
        int sourceFormat, uint mode, double drawWidth, double drawHeight, uint width, uint height, bool alpha)
    {
        Marshal.ThrowExceptionForHR(InitializeBitmapCom(0, 0));
        try
        {
            using FakeDeviceObject deviceObject = new();
            using FakeSurfaceObject staging = new(isVideoMemory: false);
            using FakeSurfaceObject destination = new(isVideoMemory: true);
            using FakeTextureObject texture = new();
            _surfaceToReturn = (nint)staging.Surface;
            _videoMemorySurface = (nint)destination.Surface;
            _textureToReturn = (nint)texture.Texture;
            _captureBitmapUpdates = _bitmapUpdates;
            byte* pixels = stackalloc byte[16 * 8 * 4];
            _stagingPixels = (nint)pixels;
            var caps = new Caps9 { Caps2 = D3D9.Caps2Canshareresource, MaxTextureWidth = 32, MaxTextureHeight = 32 };
            caps.MaxSimultaneousTextures = caps.MaxTextureBlendStages = 8;
            var magnification = new List<uint>();
            using var device = new Direct3D9Device(deviceObject.Device, null, 0, Devtype.Hal, 0, default, capabilities: caps,
                setTextureStageState: (_, _, _) => 0, setTexture: (_, _) => 0,
                setSamplerState: (_, state, value) =>
                {
                    if (state == Samplerstatetype.Magfilter) magnification.Add(value);
                    return 0;
                });
            device.UpdateTextureFormatSupport(new(false, false, false, default, default, default, MilPixelFormat.Pbgra32Bpp, MilPixelFormat.Bgr32Bpp));
            nint bitmap = CreateNaturalMilBitmap(sourceFormat);
            try
            {
                var interpolation = mode == 3 ? MilBitmapInterpolationMode.NearestNeighbor : MilBitmapInterpolationMode.Linear;
                Assert.AreEqual(0, GeneratedHardwareVisualRenderer.TryGetNaturalBitmapProperties(device, bitmap,
                    new(0, 0, drawWidth, drawHeight), GeneratedImageTransform.Identity, 16, 8, mode, interpolation, out var properties));
                Assert.AreEqual(0, DrawRealization());
                Assert.AreEqual((width, height, alpha ? Format.A8R8G8B8 : Format.X8R8G8B8), _createdBitmapTexture);
                AssertUpdates((new(0, 0, (int)width, (int)height), new(0, 0)));
                Assert.AreEqual(0, DrawRealization());
                AssertUpdates();
                int created = _createTextureCallCount;
                var otherFilter = interpolation == MilBitmapInterpolationMode.Linear
                    ? MilBitmapInterpolationMode.NearestNeighbor : MilBitmapInterpolationMode.Linear;
                Assert.AreEqual(0, DrawRealization(otherFilter));
                AssertUpdates();
                Assert.AreEqual(created, _createTextureCallCount);
                uint initialFilter = mode == 3 ? (uint)Texturefiltertype.Point : (uint)Texturefiltertype.Linear;
                uint switchedFilter = mode == 3 ? (uint)Texturefiltertype.Linear : (uint)Texturefiltertype.Point;
                CollectionAssert.AreEqual(new[] { initialFilter, switchedFilter }, magnification.ToArray());

                MarkDirty(bitmap, new(1, 1, 5, 3));
                MarkDirty(bitmap, new(9, 3, 15, 7));
                var first = new Direct3D9SurfaceRect((int)width / 16, (int)height / 8, ((int)width * 5 + 15) / 16, ((int)height * 3 + 7) / 8);
                var second = new Direct3D9SurfaceRect((int)width * 9 / 16, (int)height * 3 / 8, ((int)width * 15 + 15) / 16, ((int)height * 7 + 7) / 8);
                _failAtUpdate = 2;
                Assert.AreEqual(Direct3D9Factory.GenericFailureHResult, DrawRealization());
                AssertUpdates((first, new(first.Left, first.Top)), (second, new(second.Left, second.Top)));
                _failAtUpdate = 0;
                Assert.AreEqual(0, DrawRealization());
                AssertUpdates((first, new(first.Left, first.Top)), (second, new(second.Left, second.Top)));
                MarkDirty(bitmap, new(0, 0, 16, 8));
                Assert.AreEqual(0, DrawRealization());
                AssertUpdates((new(0, 0, (int)width, (int)height), new(0, 0)));

                int DrawRealization(MilBitmapInterpolationMode? filter = null)
                {
                    using Direct3D9DeviceEntryGuard entry = new(device);
                    using Direct3D9UseContextGuard use = new(device);
                    var draw = Direct3D9NaturalBitmapCache.CreateDrawSource(device, bitmap,
                        properties with { InterpolationMode = filter ?? interpolation }, Matrix3x2.Identity);
                    int result = draw.Realize();
                    return result < 0 ? result : draw.SendDeviceStates!(0, 0);
                }
            }
            finally
            {
                Direct3D9Factory.Release(bitmap);
                _stagingPixels = 0;
            }
        }
        finally { UninitializeBitmapCom(); }
    }

    [LibraryImport("ole32.dll", EntryPoint = "CoInitializeEx")]
    private static partial int InitializeBitmapCom(nint reserved, uint flags);

    [LibraryImport("ole32.dll", EntryPoint = "CoUninitialize")]
    private static partial void UninitializeBitmapCom();
}
