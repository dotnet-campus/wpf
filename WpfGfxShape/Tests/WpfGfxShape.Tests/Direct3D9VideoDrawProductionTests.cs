using System.Numerics;
using Silk.NET.Direct3D9;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

public sealed partial class Direct3D9SurfaceRenderTargetTests
{
    [TestMethod]
    public unsafe void WhenProductionVideoUsesProvidedBitmapThenPrefilterAndBitmapPipelineMatchNativeOrder()
    {
        using FakeVideoBitmapSource bitmapSource = new();
        using var objects = Direct3D9Factory.Create();
        using var device = objects.CreateDevice();
        using var renderTarget = CreateBitmapTarget(device, out var surface);
        Direct3D9VideoRenderState renderState = new() { PrefilterEnabled = true };
        List<string> calls = [];
        bitmapSource.ObserveFrame(calls, renderState, 0);
        Matrix4x4 worldToDevice = Matrix4x4.CreateTranslation(3, 4, 0);

        int result = renderTarget.ProductionDrawVideo(renderState, null, bitmapSource.Pointer,
            new(new(worldToDevice, new(1, 2, 3, 4), PrefilterEnabled: true), 0));

        Assert.AreEqual((0, true, "Format:False:1:0|Draw:True:False:1:0|Format:False:3:0", 3, 3),
            (result, renderState.PrefilterEnabled, string.Join('|', calls), _videoBitmapAddRefCount, _videoBitmapReleaseCount));
        AssertBitmapPixels(device, surface, new(4, 6, 7, 10));
    }

    [TestMethod]
    public unsafe void WhenProductionVideoSurfaceBeginSucceedsThenEndRenderRunsAfterBitmapPipelineFailure()
    {
        using FakeVideoBitmapSource bitmapSource = new();
        using Direct3D9Device device = CreateClearDevice([]);
        using Direct3D9SurfaceRenderTarget renderTarget = new(device, MultisampleType.MultisampleNone);
        Direct3D9VideoRenderState renderState = new() { PrefilterEnabled = true };
        List<string> calls = [];
        bitmapSource.ObserveFrame(calls, renderState, Direct3D9Factory.GenericFailureHResult);

        int result = renderTarget.ProductionDrawVideo(
            renderState,
            new Direct3D9VideoSurfaceRenderer(
                (Direct3D9Device _, out nint source) =>
                {
                    calls.Add("Begin");
                    source = bitmapSource.Pointer;
                    return 0;
                },
                () =>
                {
                    calls.Add($"End:{renderState.PrefilterEnabled}:{_videoBitmapReleaseCount}");
                    return Direct3D9Factory.InvalidCallHResult;
                }),
            0, new(new(Matrix4x4.Identity), 0));

        Assert.AreEqual(
            (Direct3D9Factory.GenericFailureHResult, true, "Begin|Draw:True:False:0:0|End:False:0", 0, 1, false, false),
            (result, renderState.PrefilterEnabled, string.Join('|', calls), _videoBitmapAddRefCount,
                _videoBitmapReleaseCount, device.IsEntered(), device.IsInUseContext()));
    }

    [TestMethod]
    public unsafe void WhenProductionVideoSurfaceBeginFailsThenEndAndBitmapPipelineAreSkipped()
    {
        using FakeVideoBitmapSource bitmapSource = new();
        using Direct3D9Device device = CreateClearDevice([]);
        using Direct3D9SurfaceRenderTarget renderTarget = new(device, MultisampleType.MultisampleNone);
        Direct3D9VideoRenderState renderState = new() { PrefilterEnabled = true };
        List<string> calls = [];

        int result = renderTarget.ProductionDrawVideo(
            renderState,
            new Direct3D9VideoSurfaceRenderer(
                (Direct3D9Device _, out nint source) =>
                {
                    calls.Add("Begin");
                    source = bitmapSource.Pointer;
                    return Direct3D9Factory.GenericFailureHResult;
                },
                () =>
                {
                    calls.Add("End");
                    return 0;
                }),
            0, new(new(Matrix4x4.Identity), 0));

        Assert.AreEqual(
            (Direct3D9Factory.GenericFailureHResult, true, "Begin", 0, 0, 1),
            (result, renderState.PrefilterEnabled, string.Join('|', calls), bitmapSource.SizeCalls,
                _videoBitmapAddRefCount, _videoBitmapReleaseCount));
    }
}
