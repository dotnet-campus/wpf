using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Direct3D9;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

public sealed partial class Direct3D9SurfaceRenderTargetTests
{
    [TestMethod]
    public unsafe void WhenBitmapBrushIsBorrowedThenDeviceRetainsClearedBrushWithoutOwningSource()
    {
        using FakeVideoBitmapSource source = new();
        using Direct3D9Device device = CreateClearDevice([]);
        using Direct3D9DeviceEntryGuard entry = new(device);
        Assert.AreEqual(0, device.GetScratchDrawBitmapBrushNoAddRef(out var brush));
        Assert.IsNotNull(brush);
        Assert.AreEqual((1u, MilBitmapWrapMode.Tile, false, Matrix4x4.Identity, (nint)0),
            (brush.Uniqueness, brush.WrapMode, brush.IsSampleSpace, brush.BitmapToSamplingSpace, brush.BitmapSource));
        var mapping = Matrix4x4.CreateTranslation(3, 4, 0);
        brush.SetBitmap(source.Pointer, mapping);
        Assert.AreEqual((2u, MilBitmapWrapMode.Extend, true, mapping, source.Pointer),
            (brush.Uniqueness, brush.WrapMode, brush.IsSampleSpace, brush.BitmapToSamplingSpace, brush.BitmapSource));
        brush.ClearBitmap();
        Assert.AreEqual(0, device.GetScratchDrawBitmapBrushNoAddRef(out var reused));
        Assert.AreEqual((true, 3u, (nint)0, 0, 0), (ReferenceEquals(brush, reused), brush.Uniqueness,
            brush.BitmapSource, _videoBitmapAddRefCount, _videoBitmapReleaseCount));
    }

    [TestMethod]
    public unsafe void WhenBitmapTargetBindingFailsThenScratchBrushIsNotSet()
    {
        using FakeVideoBitmapSource source = new();
        using Direct3D9Device device = CreateEnsureStateDevice([], failRenderTarget: true);
        using Direct3D9SurfaceRenderTarget target = new(device, MultisampleType.MultisampleNone,
            renderTargetSurface: CreateSurface(), width: 16, height: 16);
        using var color = new Direct3D9ConstantColorSource(new(1, 1, 1, 1));
        var bitmap = new GeneratedHardwareBitmapOperations(device, color.PipelineColorSource,
            GeneratedImageTransform.Identity, new(0, 0, 16, 16), MilCompositingMode.SourceOver);

        int result = target.ProductionDrawBitmap(new(0, 0, 4, 4), bitmap, bitmapSource: source.Pointer);

        Assert.AreEqual(0, device.GetScratchDrawBitmapBrushNoAddRef(out var brush));
        Assert.IsNotNull(brush);
        Assert.AreEqual((Direct3D9Factory.GenericFailureHResult, 1u, (nint)0, false, false),
            (result, brush.Uniqueness, brush.BitmapSource, device.IsEntered(), device.IsInUseContext()));
    }

    [TestMethod]
    public unsafe void WhenProductionBitmapDrawRunsThenScratchBrushShapeAndPipelineUseNativeOrder()
    {
        using FakeVideoBitmapSource source = new();
        using var objects = Direct3D9Factory.Create();
        using var device = objects.CreateDevice();
        using var target = CreateBitmapTarget(device, out var surface);
        var mapping = Matrix4x4.CreateTranslation(3, 4, 0);

        int result = target.ProductionDrawBitmap(new(mapping, new(1, 2, 3, 4)), source.Pointer, 0);

        Assert.AreEqual(0, result);
        Assert.AreEqual(0, device.GetScratchDrawBitmapBrushNoAddRef(out var brush));
        Assert.IsNotNull(brush);
        Assert.AreEqual((3u, (nint)0, mapping, 1, 1, 2, 2), (brush.Uniqueness, brush.BitmapSource,
            brush.BitmapToSamplingSpace, source.SizeCalls, _videoBitmapCopyCalls, _videoBitmapAddRefCount, _videoBitmapReleaseCount));
        AssertBitmapPixels(device, surface, new(4, 6, 7, 10));
    }

    [TestMethod]
    public unsafe void WhenProductionBitmapHardwareIsUnsupportedThenSoftwareFallbackRunsAndTemporaryStateIsReleased()
    {
        using FakeVideoBitmapSource source = new();
        using var objects = Direct3D9Factory.Create();
        using var device = objects.CreateDevice();
        using var target = CreateBitmapTarget(device, out var surface);
        Direct3D9SurfaceRect clip = new(0, 0, 16, 16);
        var sampling = new GeneratedBitmapSampling(new(0, 0, 16, 16), GeneratedImageTransform.Identity, clip)
        {
            NeedsSoftwareTiles = true
        };
        var bounds = new Direct3D9DelayedBounds();
        bounds.SetBoundsRectAndInverseTransform(new(0.5f, 0.5f, 15.5f, 15.5f), Matrix3x2.Identity);
        Assert.AreEqual(0, Direct3D9ProductionPipelineBuilder.DeriveBitmapSource(device, source.Pointer,
            Matrix3x2.Identity, bounds, MilPixelFormat.Pbgra32Bpp, false, true, out var owner, out var color));
        using (owner)
        {
            Assert.IsNotNull(color);
            var bitmap = new GeneratedHardwareBitmapOperations(device, color, GeneratedImageTransform.Identity, clip, MilCompositingMode.SourceOver);
            _videoBitmapFirstCopyResult = Direct3D9Factory.NotImplementedHResult;

            int result = target.ProductionDrawBitmap(new(0, 0, 16, 16), bitmap, true, sampling, source.Pointer);

            Assert.AreEqual(0, result);
            Assert.IsTrue(_videoBitmapCopyCalls > 1);
            Assert.AreEqual(clip, sampling.BrushContext?.RenderingBounds);
        }
        Assert.AreEqual(0, device.GetScratchDrawBitmapBrushNoAddRef(out var brush));
        Assert.IsNotNull(brush);
        Assert.AreEqual((3u, (nint)0, 0, false, false), (brush.Uniqueness, brush.BitmapSource,
            _videoBitmapAddRefCount - _videoBitmapReleaseCount, device.IsEntered(), device.IsInUseContext()));
        AssertBitmapPixels(device, surface, clip);
    }

    [TestMethod]
    public unsafe void WhenProductionBitmapGetSizeFailsThenBrushAndPipelineAreNotInitialized()
    {
        using FakeVideoBitmapSource source = new(getSizeResult: Direct3D9Factory.GenericFailureHResult);
        List<string> calls = [];
        using var device = CreateEnsureStateDevice(calls);
        using Direct3D9SurfaceRenderTarget target = new(device, MultisampleType.MultisampleNone,
            renderTargetSurface: CreateSurface(), width: 16, height: 16);

        int result = target.ProductionDrawBitmap(new(Matrix4x4.Identity), source.Pointer, source.Pointer);

        Assert.AreEqual(0, device.GetScratchDrawBitmapBrushNoAddRef(out var brush));
        Assert.IsNotNull(brush);
        Assert.AreEqual((Direct3D9Factory.GenericFailureHResult, 1, 0, 1u, (nint)0, 0, 0),
            (result, source.SizeCalls, calls.Count, brush.Uniqueness, brush.BitmapSource, _videoBitmapAddRefCount, _videoBitmapReleaseCount));
    }

    [TestMethod]
    [DataRow(0, false)]
    [DataRow(1, false)]
    [DataRow(2, true)]
    public unsafe void WhenOrdinaryBitmapIsClippedThenOnlyVisiblePixelsReachPipelineRealization(int scenario, bool realizes)
    {
        using FakeVideoBitmapSource source = new();
        using var objects = Direct3D9Factory.Create();
        using var device = objects.CreateDevice();
        using var target = CreateBitmapTarget(device, out var surface, 4);
        Direct3D9SurfaceRect clip = scenario == 0 ? default : new(0, 0, 8, 8);
        Direct3D9PointAndSizeRect rectangle = new(scenario == 1 ? 4 : 3, 0, 3, 1);

        Assert.AreEqual(0, target.ProductionDrawBitmap(new(Matrix4x4.Identity, rectangle, clip), source.Pointer, 0));
        Assert.AreEqual(realizes ? 1 : 0, _videoBitmapCopyCalls);
        AssertBitmapPixels(device, surface, realizes ? new(3, 0, 4, 1) : default, 4);
    }

    private static unsafe Direct3D9SurfaceRenderTarget CreateBitmapTarget(Direct3D9Device device, out Direct3D9Surface surface, int size = 16)
    {
        using Direct3D9DeviceEntryGuard entry = new(device);
        using Direct3D9UseContextGuard use = new(device);
        device.UpdateTextureFormatSupport(new(false, false, false, default, default, default, MilPixelFormat.Pbgra32Bpp, MilPixelFormat.Bgr32Bpp));
        surface = device.CreateRenderTarget((uint)size, (uint)size, lockable: true);
        Assert.AreEqual(0, device.ColorFill(surface.SurfaceForDeviceCall, null, 0xff000000));
        return new(device, MultisampleType.MultisampleNone, renderTargetSurface: surface,
            pixelFormat: MilPixelFormat.Pbgra32Bpp, width: (uint)size, height: (uint)size);
    }

    private static unsafe void AssertBitmapPixels(Direct3D9Device device, Direct3D9Surface surface, Direct3D9SurfaceRect expected, int size = 16)
    {
        using Direct3D9DeviceEntryGuard entry = new(device);
        Assert.AreEqual(0, device.EndScene());
        Assert.AreEqual(0, surface.LockRect(out var locked, new(0, 0, size, size), 0x10));
        try
        {
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                bool inside = x >= expected.Left && x < expected.Right && y >= expected.Top && y < expected.Bottom;
                Assert.AreEqual(inside ? BitmapPixel : 0xff000000u, ((uint*)((byte*)locked.PBits + y * locked.Pitch))[x], $"({x},{y})");
            }
        }
        finally { Assert.AreEqual(0, surface.UnlockRect()); }
    }

    private const uint BitmapPixel = 0xff00ff00;
    private static int _videoBitmapFormatResult;
    private static int _videoBitmapCopyCalls;
    private static int _videoBitmapFirstCopyResult;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe int GetVideoBitmapFormat(nint instance, MilPixelFormat* format)
    {
        _frameCalls?.Add($"Format:{_frameState?.PrefilterEnabled}:{_videoBitmapAddRefCount}:{_videoBitmapReleaseCount}");
        *format = MilPixelFormat.Pbgra32Bpp;
        return _videoBitmapFormatResult;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe int CopyVideoBitmapPixels(nint instance, Direct3D9BitmapSourceRectangle* region, uint stride, uint size, byte* pixels)
    {
        if (++_videoBitmapCopyCalls == 1 && _videoBitmapFirstCopyResult < 0) return _videoBitmapFirstCopyResult;
        for (int y = 0; y < region->Height; y++)
            new Span<uint>(pixels + y * stride, region->Width).Fill(BitmapPixel);
        return 0;
    }
}
