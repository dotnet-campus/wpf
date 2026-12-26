using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
[SupportedOSPlatform("windows5.1.2600")]
public sealed class Direct3D9SoftwareRenderTargetSurfaceTests
{
    private Direct3D9Device? _device;
    private FakeSoftwareVideoBitmapSource? _source;
    private FakeSoftwareVideoBitmapSource Source => _source ??= new();
    private static readonly MilRectD Frame = new(0, 0, 4, 3);
    private static SoftwareImageDrawingContext Context(Direct3D9SurfaceRect? clip = null) =>
        new(GeneratedImageTransform.Identity, clip, 1, MilCompositingMode.SourceCopy, PrefilterEnabled: true);

    private int DrawBitmap(Direct3D9SoftwareRenderTargetSurface target, Direct3D9SurfaceRect clip) =>
        target.DrawBitmap(Source.Pointer, Frame, Context(clip));
    private Direct3D9SoftwarePixelBuffer _buffer = null!;

    private unsafe Direct3D9Device Device => _device ??= new(
        null, null, 0, Silk.NET.Direct3D9.Devtype.SW, 0, new Silk.NET.Direct3D9.PresentParameters(windowed: true));

    [TestCleanup]
    public void DisposeDevice()
    {
        _source?.Dispose();
        _device?.Dispose();
        if (_buffer is not null) Assert.IsFalse(_buffer.IsLocked);
    }

    private void QueueResource(List<string> calls, string name = "Cleanup")
    {
        PendingResource resource = new(Device.ResourceManager, calls, name);
        Device.ResourceManager.UnusedNotification(resource);
    }

    private sealed class PendingResource(Direct3D9ResourceManager manager, List<string> calls, string name)
        : Direct3D9Resource(manager)
    {
        protected override void ReleaseD3DResources() => calls.Add(name);
    }

    [TestMethod]
    public void WhenRenderingThreeDThenTargetRemainsLockedUntilEndAndResourcesAreCleanedAfterEachOperation()
    {
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(surfacePixels, calls);
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("Create");
                surface = software3DSurface;
                return 0;
            });

        QueueResource(calls);
        int beginResult = renderTarget.Begin3D(
            new Direct3D9SurfaceRect(-1, 1, 3, 5),
            useZBuffer: true,
            z: 0.5f);
        QueueResource(calls);
        int drawResult = renderTarget.DrawMesh3D(() =>
        {
            calls.Add("Draw");
            return 0;
        });
        QueueResource(calls);
        int endResult = renderTarget.End3D();

        Assert.AreEqual(
            (0, 0, 0, false, true, "Create|Ensure|SurfaceLock:0,1,3,3|SurfaceUnlock|Depth:0.5:True|Cleanup|Draw|Cleanup|EndSurface|SurfaceLock:0,1,3,3|SurfaceUnlock|Cleanup"),
            (beginResult, drawResult, endResult, renderTarget.In3D, renderTarget.HasSoftware3DSurface, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenThreeDDrawingIsDisabledThenInstructionIsConsumedAndResourcesAreCleanedOnce()
    {
        byte[] target = CreatePixels();
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(new byte[target.Length], calls);
        using Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                surface = software3DSurface;
                return 0;
            });
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        calls.Clear();

        QueueResource(calls);
        int result = renderTarget.DrawMesh3D(() =>
        {
            calls.Add("UnexpectedDraw");
            return Direct3D9Factory.GenericFailureHResult;
        }, draw3DDisabled: true);

        Assert.AreEqual((0, true, "Cleanup"), (result, renderTarget.In3D, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenThreeDMeshDrawFailsThenFailureIsPreservedAndResourcesAreCleanedOnce()
    {
        byte[] target = CreatePixels();
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(new byte[target.Length], calls);
        using Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                surface = software3DSurface;
                return 0;
            });
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        calls.Clear();

        QueueResource(calls);
        int result = renderTarget.DrawMesh3D(() =>
        {
            calls.Add("Draw");
            return Direct3D9Factory.GenericFailureHResult;
        });

        Assert.AreEqual(
            (Direct3D9Factory.GenericFailureHResult, true, "Draw|Cleanup"),
            (result, renderTarget.In3D, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenThreeDMeshDrawFailsThenEndThreeDStillCompletesPairing()
    {
        byte[] target = CreatePixels();
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(new byte[target.Length], calls);
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                surface = software3DSurface;
                return 0;
            });
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        _ = renderTarget.DrawMesh3D(() => Direct3D9Factory.GenericFailureHResult);
        calls.Clear();

        QueueResource(calls);
        int result = renderTarget.End3D();

        Assert.AreEqual(
            (0, false, "EndSurface|Cleanup"),
            (result, renderTarget.In3D, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenThreeDMeshIsDrawnOutsideThreeDThenInvalidCallIsReturnedWithoutCallbacks()
    {
        List<string> calls = [];
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            CreatePixels(),
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("UnexpectedCreate");
                surface = null;
                return 0;
            });

        int result = renderTarget.DrawMesh3D(() =>
        {
            calls.Add("UnexpectedDraw");
            return 0;
        });

        Assert.AreEqual(
            (Direct3D9Factory.WgxInvalidCallHResult, false, string.Empty),
            (result, renderTarget.In3D, string.Join('|', calls)));
    }

    [TestMethod]
    [DataRow(Direct3D9Factory.NotAvailableHResult)]
    [DataRow(Direct3D9Factory.NotFoundHResult)]
    public void WhenSoftwareRasterizerIsUnavailableThenThreeDInstructionsAreConsumed(int unavailableResult)
    {
        byte[] target = CreatePixels();
        List<string> calls = [];
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("CreateUnavailable");
                surface = null;
                return unavailableResult;
            });

        int beginResult = renderTarget.Begin3D(
            new Direct3D9SurfaceRect(0, 0, 4, 3),
            useZBuffer: false,
            z: 1f);
        int drawResult = renderTarget.DrawMesh3D(() =>
        {
            calls.Add("UnexpectedDraw");
            return Direct3D9Factory.GenericFailureHResult;
        });
        int endResult = renderTarget.End3D();

        Assert.AreEqual(
            (0, 0, 0, false, false, "CreateUnavailable"),
            (beginResult, drawResult, endResult, renderTarget.In3D, renderTarget.HasSoftware3DSurface, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenSoftwareSurfaceCreationFailsThenFailureIsReturnedAfterUnlock()
    {
        byte[] target = CreatePixels();
        List<string> calls = [];
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("CreateFailure");
                surface = null;
                return Direct3D9Factory.GenericFailureHResult;
            });

        int result = renderTarget.Begin3D(
            new Direct3D9SurfaceRect(0, 0, 4, 3),
            useZBuffer: false,
            z: 1f);

        Assert.AreEqual(
            (Direct3D9Factory.GenericFailureHResult, false, "CreateFailure"),
            (result, renderTarget.In3D, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenConstructionThrowsAfterAllocationThenCandidateIsDisposedBeforeUnlockAndRetrySucceeds()
    {
        List<string> calls = [];
        Direct3D9Software3DSurface candidate = CreateSoftware3DSurface(new byte[48], calls);
        int attempts = 0;
        using Direct3D9SoftwareRenderTargetSurface target = CreateRenderTarget(CreatePixels(), calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                if (++attempts == 1)
                {
                    surface = candidate;
                    Marshal.ThrowExceptionForHR(Direct3D9Factory.OutOfMemoryHResult, -1);
                }

                surface = CreateSoftware3DSurface(new byte[48], calls);
                return 0;
            });
        QueueResource(calls, "Release");
        Direct3D9SurfaceRect bounds = new(0, 0, 4, 3);

        int failure = target.Begin3D(bounds, false, 1);

        Assert.AreEqual((Direct3D9Factory.OutOfMemoryHResult, false, "Release"),
            (failure, target.HasSoftware3DSurface, string.Join('|', calls)));
        Assert.IsFalse(_buffer.IsLocked);
        QueueResource(calls, "Pending");
        candidate.Dispose();
        Assert.AreEqual(1, calls.Count);
        Assert.AreEqual(0, target.Begin3D(bounds, false, 1));
        Assert.AreEqual(2, attempts);
    }

    [TestMethod]
    public void WhenFormatCheckFailsThenNextBeginRetriesAndCachesOnlySuccessfulSurface()
    {
        int checks = 0;
        using Direct3D9DeviceManager manager = Direct3D9Software3DSurfaceTests.CreateSoftwareDeviceManager(
            (_, _) => ++checks == 1 ? Direct3D9Factory.GenericFailureHResult : 0);
        Direct3D9SoftwarePixelBuffer buffer = new(CreatePixels(), 16);
        using Direct3D9SoftwareRenderTargetSurface target = new(4, 3, buffer,
            (out Direct3D9Software3DSurface? surface) => Direct3D9Software3DSurface.TryCreate(
                manager, 4, 3, MilPixelFormat.Pbgra32Bpp,
                (device, format) => Direct3D9Software3DSurfaceTests.CreateSurface(format, CreatePixels(), [], device: device),
                out surface));
        Direct3D9SurfaceRect bounds = new(0, 0, 4, 3);

        Assert.AreEqual(0, checks);
        Assert.AreEqual(Direct3D9Factory.GenericFailureHResult, target.Begin3D(bounds, false, 1));
        Assert.IsFalse(buffer.IsLocked || target.HasSoftware3DSurface || target.In3D);
        Assert.AreEqual(0, target.Begin3D(bounds, false, 1));
        Assert.AreEqual(0, target.End3D());
        Assert.AreEqual(0, target.Begin3D(bounds, false, 1));
        Assert.AreEqual(2, checks);
    }

    [TestMethod]
    public void WhenSoftwareSurfaceBeginFailsThenTargetIsUnlockedBeforeResourcesAreCleaned()
    {
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(
            surfacePixels,
            calls,
            begin3D: (_, _) =>
            {
                calls.Add("DepthFailure");
                return Direct3D9Factory.GenericFailureHResult;
            });
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("Create");
                surface = software3DSurface;
                return 0;
            });

        QueueResource(calls);
        int result = renderTarget.Begin3D(
            new Direct3D9SurfaceRect(1, 0, 4, 2),
            useZBuffer: true,
            z: 0.25f);

        Assert.AreEqual(
            (Direct3D9Factory.GenericFailureHResult, false, "Create|Ensure|SurfaceLock:1,0,4,2|SurfaceUnlock|DepthFailure|Cleanup"),
            (result, renderTarget.In3D, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenTargetIsResizedThenCachedSoftwareSurfaceUsesNewBounds()
    {
        byte[] target = new byte[6 * 3 * 4];
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = new(
            width: 4,
            height: 3,
            MilPixelFormat.Pbgra32Bpp,
            ensureSurface: () => 0,
            lockSurface: (Direct3D9SurfaceRect bounds, out Direct3D9LockedPixelBuffer lockedBuffer) =>
            {
                calls.Add($"SurfaceLock:{bounds.Left},{bounds.Top},{bounds.Right},{bounds.Bottom}");
                lockedBuffer = new Direct3D9LockedPixelBuffer(surfacePixels, bounds.Top * 24 + bounds.Left * 4, 24);
                return 0;
            },
            unlockSurface: () => 0,
            begin3DInternal: (_, _) => 0,
            end3D: () => 0,
            blendWithSoftwareTarget: (_, _) => 0);
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: new(target, 24),
            createSoftware3DSurface: (out Direct3D9Software3DSurface? createdSurface) =>
            {
                createdSurface = software3DSurface;
                return 0;
            });
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 2), useZBuffer: false, z: 1f);
        _ = renderTarget.End3D();

        int resizeResult = renderTarget.Resize(6, 2);
        int beginResult = renderTarget.Begin3D(
            new Direct3D9SurfaceRect(0, 0, 8, 4),
            useZBuffer: false,
            z: 1f);

        Assert.AreEqual(
            (0, 0, "SurfaceLock:0,0,4,2|SurfaceLock:0,0,6,2"),
            (resizeResult, beginResult, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenFailedSurfaceCreationReturnsAnObjectThenItIsReleasedBeforeTargetUnlock()
    {
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(surfacePixels, calls);
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("CreateFailure");
                surface = software3DSurface;
                return Direct3D9Factory.GenericFailureHResult;
            });

        QueueResource(calls, "Release");
        int result = renderTarget.Begin3D(
            new Direct3D9SurfaceRect(0, 0, 4, 3),
            useZBuffer: false,
            z: 1f);

        Assert.AreEqual(
            (Direct3D9Factory.GenericFailureHResult, false, false, "CreateFailure|Release"),
            (result, renderTarget.In3D, renderTarget.HasSoftware3DSurface, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenSurfaceRebindingFailsThenCachedThreeDSurfaceIsReleasedAndNextBeginCreatesAnother()
    {
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        int createCount = 0;
        using Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add($"Create:{++createCount}");
                surface = CreateSoftware3DSurface(surfacePixels, calls);
                return 0;
            });
        QueueResource(calls);
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        QueueResource(calls);
        _ = renderTarget.End3D();

        QueueResource(calls, "Release");
        int setSurfaceResult = renderTarget.SetSurface(new(6, 2, MilPixelFormat.Bgr32Bpp, 0, 144));
        QueueResource(calls);
        int beginResult = renderTarget.Begin3D(
            new Direct3D9SurfaceRect(0, 0, 4, 3),
            useZBuffer: false,
            z: 1f);

        Assert.AreEqual(
            (Direct3D9Factory.InvalidArgumentHResult, 0, 2, true, "Create:1|Ensure|SurfaceLock:0,0,4,3|SurfaceUnlock|Depth:1:False|Cleanup|EndSurface|Cleanup|Release|Create:2|Ensure|SurfaceLock:0,0,4,3|SurfaceUnlock|Depth:1:False|Cleanup"),
            (setSurfaceResult, beginResult, createCount, renderTarget.HasSoftware3DSurface, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenSurfaceRebindingSucceedsThenOldBufferViewIsInvalidatedAndCachedThreeDSurfaceIsReused()
    {
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(surfacePixels, calls);
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: new(target, 16),
            createSoftware3DSurface: (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("Create");
                surface = software3DSurface;
                return 0;
            });
        Assert.AreEqual(0, renderTarget.SetSurface(new(4, 3, MilPixelFormat.Pbgra32Bpp, 96, 96)));
        var oldView = renderTarget.IntermediateBuffers.GetBuffer(0);
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        _ = renderTarget.End3D();
        calls.Clear();

        QueueResource(calls, "UnexpectedRelease");
        int result = renderTarget.SetSurface(new(2, 2, MilPixelFormat.Bgr32Bpp, 120, 144));

        Assert.AreEqual(
            (0, true, 2, typeof(InvalidOperationException), ""),
            (result, renderTarget.HasSoftware3DSurface, renderTarget.IntermediateBuffers.GetBuffer(0).Colors.Length,
                Assert.ThrowsExactly<InvalidOperationException>(() => _ = oldView.Colors.Length).GetType(), string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenSurfaceRebindingSucceedsThenReturnedSizeIsCommittedToCachedThreeDSurface()
    {
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(surfacePixels, calls);
        using Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("Create");
                surface = software3DSurface;
                return 0;
            });
        QueueResource(calls);
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        QueueResource(calls);
        _ = renderTarget.End3D();

        int setSurfaceResult = renderTarget.SetSurface(new(2, 2, MilPixelFormat.Bgr32Bpp, 120, 144));
        QueueResource(calls);
        int beginResult = renderTarget.Begin3D(
            new Direct3D9SurfaceRect(0, 0, 4, 3),
            useZBuffer: false,
            z: 1f);

        Assert.AreEqual(
            (0, 0, "Create|Ensure|SurfaceLock:0,0,4,3|SurfaceUnlock|Depth:1:False|Cleanup|EndSurface|Cleanup|Ensure|SurfaceLock:0,0,2,2|SurfaceUnlock|Depth:1:False|Cleanup"),
            (setSurfaceResult, beginResult, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenSurfaceRebindingSucceedsThenPixelFormatColorDataAndDpiStateAreCommitted()
    {
        byte[] target = CreatePixels();
        List<string> calls = [];
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                surface = null;
                return Direct3D9Factory.NotAvailableHResult;
            });

        int result = renderTarget.SetSurface(new(8, 5, MilPixelFormat.Rgba128BppFloat, 120.25, 144.75));

        Assert.AreEqual(
            (0, new Direct3D9SoftwareRenderTargetState(
                8,
                5,
                MilPixelFormat.Rgba128BppFloat,
                MilPixelFormat.Prgba128BppFloat,
                16,
                120.25f,
                144.75f)),
            (result, renderTarget.State));
    }

    [TestMethod]
    [DataRow((int) MilPixelFormat.Indexed8Bpp, Direct3D9Factory.InvalidArgumentHResult)]
    [DataRow((int) MilPixelFormat.Cmyk32Bpp, Direct3D9Factory.WinCodecInternalErrorHResult)]
    public void WhenSurfaceFormatIsInvalidThenOldStateIsPreservedAndCachedThreeDSurfaceIsReleased(
        int pixelFormatValue,
        int expectedResult)
    {
        MilPixelFormat pixelFormat = (MilPixelFormat) pixelFormatValue;
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(surfacePixels, calls);
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            target,
            calls,
            (out Direct3D9Software3DSurface? surface) =>
            {
                surface = software3DSurface;
                return 0;
            });
        QueueResource(calls);
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        QueueResource(calls);
        _ = renderTarget.End3D();
        Direct3D9SoftwareRenderTargetState oldState = renderTarget.State;

        QueueResource(calls, "Release");
        int result = renderTarget.SetSurface(new(7, 6, pixelFormat, 120, 144));

        Assert.AreEqual(
            (expectedResult, oldState, false, "Ensure|SurfaceLock:0,0,4,3|SurfaceUnlock|Depth:1:False|Cleanup|EndSurface|Cleanup|Release"),
            (result, renderTarget.State, renderTarget.HasSoftware3DSurface, string.Join('|', calls)));
    }

    [TestMethod]
    [DataRow(15, 48)]
    [DataRow(16, 47)]
    public void WhenLockedTargetLayoutIsInvalidThenItIsUnlockedBeforeThreeDSurfaceCreation(
        int stride,
        int bufferLength)
    {
        List<string> calls = [];
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: _buffer = new(new byte[bufferLength], stride),
            createSoftware3DSurface: (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("UnexpectedCreate");
                surface = null;
                return 0;
            });

        int result = renderTarget.Begin3D(
            new Direct3D9SurfaceRect(0, 0, 4, 3),
            useZBuffer: false,
            z: 1f);

        Assert.AreEqual(
            (Direct3D9Factory.InvalidArgumentHResult, false, false, string.Empty),
            (result, renderTarget.In3D, renderTarget.HasSoftware3DSurface, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenIntermediateBufferAllocationFailsThenFirstFailureCleansBindingAndPreservesOldState()
    {
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(surfacePixels, calls);
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: new(target, 16),
            createSoftware3DSurface: (out Direct3D9Software3DSurface? surface) =>
            {
                surface = software3DSurface;
                return 0;
            });
        Assert.AreEqual(0, renderTarget.SetSurface(new(4, 3, MilPixelFormat.Pbgra32Bpp, 96, 96)));
        var oldView = renderTarget.IntermediateBuffers.GetBuffer(0);
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        _ = renderTarget.End3D();
        calls.Clear();
        Direct3D9SoftwareRenderTargetState oldState = renderTarget.State;

        QueueResource(calls, "Release");
        int result = renderTarget.SetSurface(new(uint.MaxValue, 6, MilPixelFormat.Bgr32Bpp, 120, 144));

        Assert.AreEqual(
            (Direct3D9Factory.OutOfMemoryHResult, oldState, false, false, typeof(InvalidOperationException), "Release"),
            (result, renderTarget.State, renderTarget.HasSoftware3DSurface, renderTarget.IntermediateBuffers.HasAllocation,
                Assert.ThrowsExactly<InvalidOperationException>(() => _ = oldView.Colors.Length).GetType(), string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenHeightExceedsSignedBoundsThenBindingRetainsUnsignedHeightAndCachedSurface()
    {
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(surfacePixels, calls);
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: new(target, 16),
            createSoftware3DSurface: (out Direct3D9Software3DSurface? surface) =>
            {
                surface = software3DSurface;
                return 0;
            });
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        _ = renderTarget.End3D();
        calls.Clear();
        QueueResource(calls, "Release");
        int result = renderTarget.SetSurface(new(7, uint.MaxValue, MilPixelFormat.Bgr32Bpp, 120, 144));

        Assert.AreEqual((0, 7u, uint.MaxValue, true, true, 0),
            (result, renderTarget.State.Width, renderTarget.State.Height, renderTarget.HasSoftware3DSurface,
                renderTarget.IntermediateBuffers.HasAllocation, calls.Count));
        renderTarget.Dispose();
        CollectionAssert.AreEqual(new[] { "Release" }, calls);
    }

    [TestMethod]
    public void WhenCachedThreeDSurfaceIsResizedToZeroThenRenderingIsDisabledWithoutReleasingIt()
    {
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(surfacePixels, calls);
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: new(target, 16),
            createSoftware3DSurface: (out Direct3D9Software3DSurface? surface) =>
            {
                surface = software3DSurface;
                return 0;
            });
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        _ = renderTarget.End3D();
        calls.Clear();
        QueueResource(calls, "UnexpectedRelease");
        int result = renderTarget.SetSurface(new(0, 6, MilPixelFormat.Bgr32Bpp, 120, 144));

        Assert.AreEqual(
            (0, 0u, 6u, true, false, ""),
            (result, renderTarget.State.Width, renderTarget.State.Height, renderTarget.HasSoftware3DSurface,
                software3DSurface.IsRenderingEnabled, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenClearingPremultipliedTargetThenClipIsFilledBeforeUnlockWithoutDirtyNotification()
    {
        byte[] target = Enumerable.Repeat((byte) 0x11, 48).ToArray();
        Direct3D9SoftwarePixelBuffer buffer = new(target, 16);
        using Direct3D9SoftwareRenderTargetSurface renderTarget = new(4, 3, buffer);

        int result = renderTarget.Clear(
            new MilColorF(0.5f, 1f, 0f, 0f),
            new Direct3D9SurfaceRect(1, 1, 5, 4));

        Assert.AreEqual(
            (0, false, "11111111-00008080-00008080-00008080", "11111111-00008080-00008080-00008080"),
            (result, buffer.IsLocked, FormatRow(target, 16), FormatRow(target, 32)));
    }

    [DataTestMethod]
    [DataRow((int) MilPixelFormat.Bgra32Bpp)]
    [DataRow((int) MilPixelFormat.Bgr32Bpp)]
    public void WhenClearingNonPremultiplied32BppTargetThenArgbBytesIncludingAlphaAreWritten(int pixelFormatValue)
    {
        MilPixelFormat pixelFormat = (MilPixelFormat) pixelFormatValue;
        byte[] target = Enumerable.Repeat((byte) 0x11, 28).ToArray();
        List<string> calls = [];
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 2,
            height: 2,
            buffer: _buffer = new(target, 12),
            pixelFormat: pixelFormat);

        int result = renderTarget.Clear(new MilColorF(0.5f, 1f, 0f, 0f));

        Assert.AreEqual(
            (0, false, "0000FF80-0000FF80-11111111", "0000FF80-0000FF80-11111111"),
            (result, _buffer.IsLocked, FormatPixels(target, 0, 12), FormatPixels(target, 12, 12)));
    }

    [TestMethod]
    public void WhenClearClipExtendsOutsideEverySurfaceEdgeThenOnlyIntersectionIsWritten()
    {
        byte[] target = Enumerable.Repeat((byte) 0x11, 48).ToArray();
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: new(target, 16));

        int result = renderTarget.Clear(
            new MilColorF(1f, 0f, 1f, 0f),
            new Direct3D9SurfaceRect(-3, -2, 2, 2));

        Assert.AreEqual(
            (0, "00FF00FF-00FF00FF-11111111-11111111", "00FF00FF-00FF00FF-11111111-11111111", "11111111-11111111-11111111-11111111"),
            (result, FormatPixels(target, 0, 16), FormatPixels(target, 16, 16), FormatPixels(target, 32, 16)));
    }

    [TestMethod]
    public void WhenClearClipIsEmptyThenTargetIsLockedAndUnlockedWithoutWritingOrRasterizing()
    {
        byte[] target = Enumerable.Repeat((byte) 0x11, 36).ToArray();
        List<string> calls = [];
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: _buffer = new(target, 12),
            pixelFormat: MilPixelFormat.Bgr24Bpp);

        int result = renderTarget.Clear(
            new MilColorF(1f, 1f, 1f, 1f),
            new Direct3D9SurfaceRect(-4, 0, 0, 3));

        Assert.AreEqual(
            (0, false, new string('1', 72)),
            (result, _buffer.IsLocked, Convert.ToHexString(target)));
    }

    [TestMethod]
    public void WhenClearColorIsNullThenTargetIsNeitherLockedNorUnlocked()
    {
        List<string> calls = [];
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: _buffer = new([], 0));
        Assert.AreEqual(0, _buffer.Lock());
        int result = renderTarget.Clear(null);
        Assert.AreEqual((0, true), (result, _buffer.IsLocked));
        _buffer.Unlock();
    }

    [TestMethod]
    public void WhenClearingBgr24ThenOnlyClippedPixelsChangeAndPaddingIsPreserved()
    {
        byte[] target = new byte[14];
        Array.Fill(target, (byte)17);
        Direct3D9SoftwarePixelBuffer buffer = new(target, 8);
        using Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            2, 2,
            buffer,
            pixelFormat: MilPixelFormat.Bgr24Bpp);

        int result = renderTarget.Clear(new MilColorF(1f, 1f, 0f, 0f), new Direct3D9SurfaceRect(1, 0, 3, 2));

        Assert.AreEqual((0, false), (result, buffer.IsLocked));
        CollectionAssert.AreEqual(new byte[] { 17, 17, 17, 0, 0, 255, 17, 17, 17, 17, 17, 0, 0, 255 }, target);
    }

    [TestMethod]
    public void WhenClearLockedTargetValidationFailsThenRasterizerIsSkippedAndUnlockStillRuns()
    {
        byte[] target = new byte[47];
        List<string> calls = [];
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: _buffer = new(target, 16));

        int result = renderTarget.Clear(new MilColorF(1f, 1f, 1f, 1f));

        Assert.AreEqual((Direct3D9Factory.InvalidArgumentHResult, false), (result, _buffer.IsLocked));
    }

    [TestMethod]
    public void WhenDrawingBitmapThenClipIsIntersectedAndRasterizerRunsBeforeUnlock()
    {
        byte[] target = CreatePixels();
        byte[] expected = (byte[])target.Clone();
        for (int row = 1; row < 3; row++)
            MemoryMarshal.Cast<byte, uint>(expected.AsSpan(row * 16, 12)).Fill(0xff123456);
        Source.Buffer = _buffer = new(target, 16);
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer);

        int result = DrawBitmap(renderTarget, new(-2, 1, 3, 5));

        Assert.AreEqual((0, new Direct3D9SurfaceRect(0, 1, 3, 3), true),
            (result, renderTarget.GetCurrentClip(), Source.LockedDuringRead));
        CollectionAssert.AreEqual(expected, target);
    }

    [TestMethod]
    public void WhenBitmapTargetsBgr24ThenClippedScanPreservesPadding()
    {
        byte[] pixels = new byte[14];
        using var target = new Direct3D9SoftwareRenderTargetSurface(2, 2, new(pixels, 8), pixelFormat: MilPixelFormat.Bgr24Bpp);
        Assert.AreEqual(0, DrawBitmap(target, new(1, 0, 2, 2)));
        CollectionAssert.AreEqual(new byte[] { 0, 0, 0, 0x56, 0x34, 0x12, 0, 0, 0, 0, 0, 0x56, 0x34, 0x12 }, pixels);
    }

    [TestMethod]
    public void WhenBitmapClipBecomesEmptyThenOldCurrentClipIsClearedWithoutLockingAgain()
    {
        byte[] target = CreatePixels();
        Direct3D9SoftwarePixelBuffer buffer = new(target, 16);
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: buffer);

        int firstResult = DrawBitmap(renderTarget, new(1, 1, 3, 3));
        Assert.AreEqual(0, buffer.Lock());
        int secondResult = DrawBitmap(renderTarget, new(5, 1, 7, 3));

        Assert.AreEqual(
            (Direct3D9Factory.SuccessHResult, Direct3D9Factory.SuccessHResult, default(Direct3D9SurfaceRect), true),
            (firstResult, secondResult, renderTarget.GetCurrentClip(), buffer.IsLocked));
        buffer.Unlock();
    }

    [TestMethod]
    public void WhenSurfaceIsReboundThenCurrentClipUsesNewSurfaceBounds()
    {
        byte[] target = new byte[8 * 6 * 4];
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: new(target, 8 * 4));
        _ = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        int bindResult = renderTarget.SetSurface(new(2, 2, MilPixelFormat.Pbgra32Bpp, 96, 96));
        int drawResult = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        Assert.AreEqual(
            (Direct3D9Factory.SuccessHResult, Direct3D9Factory.SuccessHResult, new Direct3D9SurfaceRect(0, 0, 2, 2)),
            (bindResult, drawResult, renderTarget.GetCurrentClip()));
    }

    [TestMethod]
    public void WhenCurrentClipIsQueriedAfterDisposeThenObjectDisposedExceptionIsThrown()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(
            CreatePixels(),
            [],
            (out Direct3D9Software3DSurface? surface) =>
            {
                surface = null;
                return Direct3D9Factory.SuccessHResult;
            });
        renderTarget.Dispose();

        Action queryCurrentClip = () => renderTarget.GetCurrentClip();

        Assert.ThrowsExactly<ObjectDisposedException>(queryCurrentClip);
    }

    [TestMethod]
    public void WhenBitmapClipIsEmptyThenInstructionIsConsumedWithoutLocking()
    {
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new([], 0));
        Assert.AreEqual(0, _buffer.Lock());
        int result = DrawBitmap(renderTarget, new(5, 1, 7, 3));
        Assert.IsTrue(_buffer.IsLocked);
        _buffer.Unlock();

        Assert.AreEqual((0, 0), (result, Source.Calls.Count));
    }

    [TestMethod]
    public void WhenBitmapRasterizerFailsThenFirstFailureIsReturnedBeforeUnlock()
    {
        byte[] target = CreatePixels();
        Source.CopyResult = Direct3D9Factory.OutOfMemoryHResult;
        Source.Buffer = _buffer = new(target, 16);
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer);

        int result = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        Assert.AreEqual((Direct3D9Factory.OutOfMemoryHResult, true, false),
            (result, Source.LockedDuringRead, _buffer.IsLocked));
    }

    [TestMethod]
    public void WhenBitmapRasterizerInitializationFailsThenCachedRasterizerCanBeRetried()
    {
        byte[] target = CreatePixels();
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(target, 16));
        Source.FormatResult = Direct3D9Factory.GenericFailureHResult;
        int firstResult = DrawBitmap(renderTarget, new(0, 0, 4, 3));
        Source.FormatResult = 0;
        int secondResult = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        Assert.AreEqual((Direct3D9Factory.GenericFailureHResult, 0, 2), (firstResult, secondResult, Source.Calls.Count));
    }

    [TestMethod]
    public void WhenBitmapRasterizerMatrixInitializationCannotRenderThenCachedRasterizerCanBeRetried()
    {
        byte[] target = CreatePixels();
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(target, 16));
        Source.FormatResult = Direct3D9Factory.NonInvertibleMatrixHResult;
        int firstResult = DrawBitmap(renderTarget, new(0, 0, 4, 3));
        Source.FormatResult = 0;
        int secondResult = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        Assert.AreEqual((0, 0, 2), (firstResult, secondResult, Source.Calls.Count));
    }

    [TestMethod]
    public void WhenBitmapLockConflictsThenFailureIsPreserved()
    {
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(CreatePixels(), 16));
        Assert.AreEqual(0, _buffer.Lock());
        int result = DrawBitmap(renderTarget, new(0, 0, 4, 3));
        Assert.AreEqual((Direct3D9Factory.WgxInvalidCallHResult, true, 0), (result, _buffer.IsLocked, Source.Calls.Count));
        _buffer.Unlock();
    }

    [TestMethod]
    [DataRow(Direct3D9Factory.NonInvertibleMatrixHResult)]
    [DataRow(Direct3D9Factory.BadNumberHResult)]
    public void WhenBitmapCannotRenderThenInstructionIsConsumedBeforeUnlock(int noRenderResult)
    {
        byte[] target = CreatePixels();
        Source.Buffer = _buffer = new(target, 16);
        Source.FormatResult = noRenderResult;
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer);
        int result = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        Assert.AreEqual((0, true), (result, Source.LockedDuringRead));
    }

    [TestMethod]
    public void WhenClearLockFailsThenFirstFailureIsReturnedWithoutUnlocking()
    {
        List<string> calls = [];
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: _buffer = new(CreatePixels(), 16));
        Assert.AreEqual(0, _buffer.Lock());

        int result = renderTarget.Clear(new MilColorF(1f, 1f, 1f, 1f));

        Assert.AreEqual(
            (Direct3D9Factory.WgxInvalidCallHResult, true),
            (result, _buffer.IsLocked));
        _buffer.Unlock();
        Assert.AreEqual(0, renderTarget.Clear(new MilColorF(1f, 1f, 1f, 1f)));
    }

    [TestMethod]
    public void WhenDrawingPathWithFillAndStrokeThenStagesShareOneLockAndUseIntersectedClip()
    {
        byte[] pixels = new byte[48];
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(pixels, 16));
        int result = DrawStrokedPath(target, Context(new(-2, 1, 3, 5)));
        Assert.AreEqual((0, new Direct3D9SurfaceRect(0, 1, 3, 3), false), (result, target.GetCurrentClip(), _buffer.IsLocked));
        CollectionAssert.AreEqual(new uint[] { 0, 0, 0, 0, 0xffff0000, 0xffff0000, 0xffff0000, 0,
            0xff0000ff, 0xff0000ff, 0xff0000ff, 0 }, MemoryMarshal.Cast<byte, uint>(pixels).ToArray());
    }

    private static int DrawStrokedPath(Direct3D9SoftwareRenderTargetSurface target, SoftwareImageDrawingContext context)
    {
        GeneratedPenResource pen = new(1, 10, MilPenCap.Flat, MilPenCap.Flat, MilPenCap.Flat, MilPenJoin.Miter);
        return target.DrawPath(context, null, GradientTexture.CreateConstant(0xff0000ff),
            stroke: ([new([new(0, 1.5), new(4, 1.5)], false)], pen, GradientTexture.CreateConstant(0xffff0000)));
    }

    [TestMethod]
    public void WhenPathFillFailsThenStrokeStagesAreSkippedAndFirstFailureIsReturnedBeforeUnlock()
    {
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(new byte[24], 8),
            pixelFormat: MilPixelFormat.Bgr16Bpp565);
        int result = DrawStrokedPath(target, Context());
        Assert.AreEqual((Direct3D9Factory.NotImplementedHResult, false), (result, _buffer.IsLocked));
        CollectionAssert.AreEqual(new byte[24], _buffer.Pixels);
    }

    [TestMethod]
    [DataRow(float.NaN)]
    [DataRow(float.PositiveInfinity)]
    public void WhenPathStageCannotRenderThenInstructionIsConsumedAfterUnlock(float thickness)
    {
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(new byte[48], 16));
        int result = target.DrawPath(Context(), null, null, stroke: ([new([new(0, 1), new(4, 1)], false)],
            new(thickness, 10, default, default, default, default), GradientTexture.CreateConstant(0xffff0000)));
        Assert.AreEqual((0, false), (result, _buffer.IsLocked));
        CollectionAssert.AreEqual(new byte[48], _buffer.Pixels);
    }

    [TestMethod]
    public void WhenDrawingInfinitePathThenSharedPathPipelineOnlyFillsIntersectedClip()
    {
        byte[] pixels = new byte[48];
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(pixels, 16));
        int result = target.DrawInfinitePath(Context(new(-2, 1, 3, 5)), GradientTexture.CreateConstant(0xff0000ff));
        Assert.AreEqual(0, result);
        CollectionAssert.AreEqual(new uint[] { 0, 0, 0, 0, 0xff0000ff, 0xff0000ff, 0xff0000ff, 0,
            0xff0000ff, 0xff0000ff, 0xff0000ff, 0 }, MemoryMarshal.Cast<byte, uint>(pixels).ToArray());
    }

    [TestMethod]
    [DataRow(4, 0)]
    [DataRow(0, 3)]
    public void WhenInfinitePathClipIsEmptyThenInstructionIsConsumedWithoutLocking(int left, int top)
    {
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new([], 0));
        int result = target.DrawInfinitePath(Context(new(left, top, 6, 6)), GradientTexture.CreateConstant(0xff000000));
        Assert.AreEqual((0, false), (result, _buffer.IsLocked));
    }

    [TestMethod]
    public unsafe void WhenDrawingGlyphsThenBitmapOpacityAndClipApplyToClearTypePixels()
    {
        byte[] target = new byte[48];
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(target, 16), forceClearType: true);
        using var bitmap = new SoftwareBitmapOwner();
        new Span<byte>(bitmap.Bitmap->Pixels, (int)bitmap.Bitmap->Size).Fill(255);
        nint brush = Abi.NativeImmediateSolidRealization.CreateBitmap(bitmap.Mil, opacity: 0.625f);
        try
        {
            var glyph = GeneratedGlyphAlpha.FromTexture([255, 255, 255, 255, 255, 255], new(0, 0, 1, 2));
            int result = renderTarget.DrawGlyphs(new(-2, 1, 3, 5), brush, 0, 0, 0, glyph);
            Assert.AreEqual((0, new Direct3D9SurfaceRect(0, 1, 3, 3), 0, 158),
                (result, renderTarget.GetCurrentClip(), (int)target[3], (int)target[19]));
        }
        finally { Abi.NativeImmediateSolidRealization.ReleaseOwner(brush); }
    }

    [TestMethod]
    public void WhenDrawingGlyphsToStraightAlphaTargetThenClearTypeIsSupported()
    {
        byte[] target = new byte[48];
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, new(target, 16), pixelFormat: MilPixelFormat.Bgra32Bpp);
        int result = DrawSolidGlyphs(renderTarget);
        Assert.AreEqual((0, 0x00fd0000u), (result, BitConverter.ToUInt32(target)));
    }

    [TestMethod]
    public void WhenGlyphBrushIsEmptyThenInstructionIsConsumedWithoutLocking()
    {
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(CreatePixels(), 16));
        Assert.AreEqual(0, _buffer.Lock());
        nint brush = Abi.NativeImmediateSolidRealization.Create(null);
        try
        {
            int result = renderTarget.DrawGlyphs(new(0, 0, 4, 3), brush, 0, 0, 0, RedSubpixel());
            Assert.AreEqual((0, true), (result, _buffer.IsLocked));
        }
        finally
        {
            Abi.NativeImmediateSolidRealization.ReleaseOwner(brush);
            _buffer.Unlock();
        }
    }

    [TestMethod]
    [DataRow(Direct3D9Factory.NonInvertibleMatrixHResult)]
    [DataRow(Direct3D9Factory.BadNumberHResult)]
    public unsafe void WhenGlyphBrushRealizationCannotRenderThenInstructionIsConsumedBeforeBrushAccess(int noRenderResult)
    {
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(CreatePixels(), 16), associatedDisplayIndex: 7);
        nint* table = stackalloc nint[11];
        table[6] = (nint)(delegate* unmanaged[Thiscall]<nint*, uint, uint, nint, nint, nint, int>)&FailRealization;
        table[10] = (nint)(delegate* unmanaged[Thiscall]<nint*, byte, nint>)&UnexpectedBrush;
        nint* instance = stackalloc nint[] { (nint)table, noRenderResult, 0 };
        int result = target.DrawGlyphs(new(0, 0, 4, 3), (nint)instance, 1, 2, 3, RedSubpixel());
        Assert.AreEqual((0, (nint)1), (result, instance[2]));
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvThiscall)])]
    private static unsafe int FailRealization(nint* self, uint cache, uint display, nint brushContext, nint context, nint creator)
    {
        self[2] = cache == 0 && display == 7 && brushContext == 1 && context == 2 && creator == 3 ? 1 : -1;
        return (int)self[1];
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvThiscall)])]
    private static unsafe nint UnexpectedBrush(nint* self, byte transparent)
    {
        self[2] = -2;
        return 0;
    }

    [TestMethod]
    public void WhenGlyphTargetLockFailsThenFailureIsPreservedWithoutUnlocking()
    {
        Direct3D9SoftwarePixelBuffer buffer = new(CreatePixels(), 16);
        Assert.AreEqual(0, buffer.Lock());
        using Direct3D9SoftwareRenderTargetSurface renderTarget = new(4, 3, buffer);
        int result = DrawSolidGlyphs(renderTarget);
        Assert.AreEqual((Direct3D9Factory.WgxInvalidCallHResult, true), (result, buffer.IsLocked));
        buffer.Unlock();
    }

    [TestMethod]
    [DataRow(Direct3D9Factory.NonInvertibleMatrixHResult)]
    [DataRow(Direct3D9Factory.BadNumberHResult)]
    public void WhenGlyphRasterizerCannotRenderThenInstructionIsConsumedAfterUnlock(int noRenderResult)
    {
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(CreatePixels(), 16));
        Source.SizeResult = noRenderResult;
        Source.Buffer = _buffer;
        nint brush = Abi.NativeImmediateSolidRealization.CreateBitmap(Source.Pointer);
        try
        {
            int result = target.DrawGlyphs(new(0, 0, 4, 3), brush, 0, 0, 0, RedSubpixel());
            Assert.AreEqual((0, true, false), (result, Source.LockedDuringRead, _buffer.IsLocked));
        }
        finally { Abi.NativeImmediateSolidRealization.ReleaseOwner(brush); }
    }

    [TestMethod]
    public void WhenPathLockSucceedsWithNullPixelsThenUnexpectedFailureSkipsAllPathStagesBeforeUnlock()
    {
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(null!, 16));
        int result = DrawStrokedPath(target, Context());
        Assert.AreEqual((Direct3D9Factory.UnexpectedHResult, false), (result, _buffer.IsLocked));
    }

    [TestMethod]
    [DataRow(15, 48)]
    [DataRow(16, 47)]
    public void WhenPathLockedTargetLayoutIsInvalidThenValidationFailureSkipsAllPathStagesBeforeUnlock(
        int stride,
        int bufferLength)
    {
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(new byte[bufferLength], stride));
        int result = DrawStrokedPath(target, Context());
        Assert.AreEqual((Direct3D9Factory.InvalidArgumentHResult, false), (result, _buffer.IsLocked));
    }

    [TestMethod]
    public void WhenGlyphLockSucceedsWithNullPixelsThenUnexpectedFailureSkipsRasterizerBeforeUnlock()
    {
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(null!, 16));
        Assert.AreEqual(Direct3D9Factory.UnexpectedHResult, DrawSolidGlyphs(target));
    }

    [TestMethod]
    [DataRow(15, 48)]
    [DataRow(16, 47)]
    public void WhenGlyphLockedTargetLayoutIsInvalidThenValidationFailureSkipsRasterizerBeforeUnlock(
        int stride,
        int bufferLength)
    {
        using var target = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(new byte[bufferLength], stride));
        Assert.AreEqual(Direct3D9Factory.InvalidArgumentHResult, DrawSolidGlyphs(target));
    }

    [TestMethod]
    public unsafe void WhenSoftwareVideoRendererReturnsFrameThenDrawEndReleaseAndStateRestoreMatchNativeOrder()
    {
        byte[] pixels = CreatePixels();
        using var target = CreateRenderTarget(pixels, []);
        var context = Context();
        int result = target.DrawVideo(context, Source.Renderer, 0, new(0, 0, 1, 1));

        Assert.AreEqual((0, "Begin:0|Rasterizer|End|Release", true, 1, 0xff123456u),
            (result, string.Join('|', Source.Calls), context.PrefilterEnabled, Source.ReleaseCount, BitConverter.ToUInt32(pixels)));
    }

    [TestMethod]
    public void WhenSoftwareVideoRendererReturnsNoFrameThenEndRenderRunsWithoutChangingPrefilterState()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);
        Source.EmptyFrame = true;
        var context = Context();
        int result = renderTarget.DrawVideo(context, Source.Renderer, 0, Frame);
        Assert.AreEqual((0, "Begin:0|End", true), (result, string.Join('|', Source.Calls), context.PrefilterEnabled));
    }

    [TestMethod]
    public void WhenSoftwareVideoBeginRenderFailsThenFailureIsPreservedWithoutEndRenderOrDraw()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);
        Source.BeginResult = Direct3D9Factory.GenericFailureHResult;
        var context = Context();
        int result = renderTarget.DrawVideo(context, Source.Renderer, 0, Frame);
        Assert.AreEqual((Direct3D9Factory.GenericFailureHResult, "Begin:0|Release", true),
            (result, string.Join('|', Source.Calls), context.PrefilterEnabled));
    }

    [TestMethod]
    public unsafe void WhenSoftwareVideoUsesDirectBitmapThenAddRefAndReleaseAreBalanced()
    {
        using FakeSoftwareVideoBitmapSource bitmapSource = new();
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);
        var renderState = Context();
        int result = renderTarget.DrawVideo(renderState, 0, bitmapSource.Pointer, Frame);

        Assert.AreEqual((0, 1, 1, true),
            (result, bitmapSource.AddRefCount, bitmapSource.ReleaseCount, renderState.PrefilterEnabled));
    }

    [TestMethod]
    public void WhenSoftwareVideoDirectBitmapIsNullThenEmptyFrameSucceedsWithoutDrawingOrChangingPrefilterState()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);
        var context = Context();
        int result = renderTarget.DrawVideo(context, 0, 0, Frame);
        Assert.AreEqual((0, default(Direct3D9SurfaceRect), true), (result, renderTarget.GetCurrentClip(), context.PrefilterEnabled));
    }

    [TestMethod]
    public unsafe void WhenSoftwareVideoDirectBitmapDrawFailsThenFailureIsPreservedAndReferenceIsReleased()
    {
        using FakeSoftwareVideoBitmapSource bitmapSource = new();
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);
        var renderState = Context() with { PrefilterEnabled = false };
        bitmapSource.CopyResult = Direct3D9Factory.GenericFailureHResult;
        int result = renderTarget.DrawVideo(renderState, 0, bitmapSource.Pointer, Frame);

        Assert.AreEqual(
            (Direct3D9Factory.GenericFailureHResult, 1, 1, false),
            (result, bitmapSource.AddRefCount, bitmapSource.ReleaseCount, renderState.PrefilterEnabled));
    }

    [TestMethod]
    public unsafe void WhenSoftwareVideoRendererDrawFailsThenCleanupOrderMatchesNativeCode()
    {
        using var target = CreateRenderTarget(CreatePixels(), []);
        var context = Context();
        Source.CopyResult = Direct3D9Factory.GenericFailureHResult;
        int result = target.DrawVideo(context, Source.Renderer, 0, Frame);

        Assert.AreEqual((Direct3D9Factory.GenericFailureHResult, "Begin:0|Rasterizer|End|Release", true),
            (result, string.Join('|', Source.Calls), context.PrefilterEnabled));
    }

    [TestMethod]
    public void WhenVideoFrameIsEmptyThenBeginAndEndDoNotRequireBitmapLock()
    {
        using var target = CreateRenderTarget(CreatePixels(), []);
        Assert.AreEqual(0, target.Begin3D(new(0, 0, 4, 3), false, 1f));
        Source.EmptyFrame = true;
        int result = target.DrawVideo(Context(), Source.Renderer, 0, Frame);
        Assert.AreEqual((0, "Begin:0|End", true), (result, string.Join('|', Source.Calls), target.In3D));
    }

    [TestMethod]
    public void WhenSoftwareVideoIsDrawnAfterDisposeThenObjectDisposedExceptionIsThrownBeforeCallbacks()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);
        renderTarget.Dispose();
        Assert.ThrowsExactly<ObjectDisposedException>(() => renderTarget.DrawVideo(Context(), Source.Renderer, 0, Frame));
        Assert.AreEqual(0, Source.Calls.Count);
    }

    [TestMethod]
    public void WhenRenderTargetTypeIsRequestedThenSoftwareRasterTypeIsReturned()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);

        InternalRenderTargetType result = renderTarget.GetRenderTargetType();

        Assert.AreEqual(InternalRenderTargetType.SoftwareRaster, result);
    }

    [TestMethod]
    public void WhenRealizationCacheIndexIsRequestedThenSoftwareCacheIndexIsReturned()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);

        uint result = renderTarget.GetRealizationCacheIndex();

        Assert.AreEqual(Direct3D9ImmediateBrushRealizer.SoftwareRealizationCacheIndex, result);
    }

    [TestMethod]
    public void WhenRenderTargetTypeIsRequestedAfterDisposeThenObjectDisposedExceptionIsThrown()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);
        renderTarget.Dispose();

        Action getRenderTargetType = () => renderTarget.GetRenderTargetType();

        Assert.ThrowsExactly<ObjectDisposedException>(getRenderTargetType);
    }

    [TestMethod]
    public void WhenRealizationCacheIndexIsRequestedAfterDisposeThenObjectDisposedExceptionIsThrown()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);
        renderTarget.Dispose();

        Action getRealizationCacheIndex = () => renderTarget.GetRealizationCacheIndex();

        Assert.ThrowsExactly<ObjectDisposedException>(getRealizationCacheIndex);
    }

    [TestMethod]
    public void WhenQueuedPresentCountIsRequestedThenSoftwareTargetReturnsZero()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);

        int result = renderTarget.GetNumQueuedPresents(out uint queuedPresentCount);

        Assert.AreEqual((0, 0u), (result, queuedPresentCount));
    }

    [TestMethod]
    public void WhenQueuedPresentCountIsRequestedAfterDisposeThenObjectDisposedExceptionIsThrown()
    {
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateRenderTarget(CreatePixels(), []);
        renderTarget.Dispose();

        Action getNumQueuedPresents = () => renderTarget.GetNumQueuedPresents(out _);

        Assert.ThrowsExactly<ObjectDisposedException>(getNumQueuedPresents);
    }

    [TestMethod]
    public void WhenDisposedThenLockedTargetAndCachedThreeDSurfaceAreReleasedOnceAndFurtherUseThrows()
    {
        byte[] target = CreatePixels();
        byte[] surfacePixels = new byte[target.Length];
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(surfacePixels, calls);
        Direct3D9SoftwareRenderTargetSurface renderTarget = new(
            width: 4,
            height: 3,
            buffer: _buffer = new(target, 16),
            createSoftware3DSurface: (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("Create");
                surface = software3DSurface;
                return 0;
            });
        Assert.AreEqual(0, renderTarget.SetSurface(new(4, 3, MilPixelFormat.Pbgra32Bpp, 96, 96)));
        var view = renderTarget.IntermediateBuffers.GetBuffer(0);
        QueueResource(calls);
        _ = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: false, z: 1f);
        QueueResource(calls, "Release");

        renderTarget.Dispose();
        renderTarget.Dispose();
        Action resize = () => renderTarget.Resize(4, 3);

        Assert.AreEqual(
            (false, false, false, "Create|Ensure|SurfaceLock:0,0,4,3|SurfaceUnlock|Depth:1:False|Cleanup|Release",
                typeof(ObjectDisposedException), typeof(ObjectDisposedException)),
            (renderTarget.In3D, renderTarget.HasSoftware3DSurface, renderTarget.IntermediateBuffers.HasAllocation, string.Join('|', calls),
                Assert.ThrowsExactly<ObjectDisposedException>(resize).GetType(),
                Assert.ThrowsExactly<ObjectDisposedException>(() => _ = view.Colors.Length).GetType()));
    }

    [TestMethod]
    [DataRow(false, (int)MilPixelFormat.Bgr32Bpp101010)]
    [DataRow(true, (int)MilPixelFormat.Prgba128BppFloat)]
    public void WhenSurfaceIsReboundThenIntermediateUsesCurrentColorSpace(bool blending, int expectedFormat)
    {
        using var target = CreateIntermediateRenderTarget();
        Assert.AreEqual(0, target.SetSurface(new(4, 3, MilPixelFormat.Bgr32Bpp101010, 96, 96)));
        var flags = blending ? Direct3D9IntermediateRenderTargetUsageFlags.ForBlending : Direct3D9IntermediateRenderTargetUsageFlags.None;
        int result = target.CreateRenderTargetBitmap(2, 2, new(flags, MilBitmapWrapMode.Extend),
            Direct3D9RenderTargetInitializationFlags.SoftwareOnly, out var bitmap);

        using (bitmap)
        {
            Assert.AreEqual(0, result);
            Assert.IsNotNull(bitmap);
            Assert.AreEqual((MilPixelFormat)expectedFormat, bitmap.CreationRequest.PixelFormat);
        }
    }

    [TestMethod]
    public void WhenSoftwareIntermediateRenderTargetSizeExceedsFloatLimitThenCreationIsRejectedBeforeFactory()
    {
        using Direct3D9SoftwareRenderTargetSurface renderTarget = CreateIntermediateRenderTarget();
        int result = renderTarget.CreateRenderTargetBitmap((1u << 24) + 1, 5, default,
            Direct3D9RenderTargetInitializationFlags.SoftwareOnly, out var bitmap);

        Assert.AreEqual((Direct3D9Factory.UnsupportedTextureSizeHResult, null), (result, bitmap));
    }

    [TestMethod]
    public unsafe void WhenSoftwareIntermediateRenderTargetIsCreatedForBlendingThenRequestAndOwnershipMatchNativeChain()
    {
        using var target = CreateIntermediateRenderTarget(MilPixelFormat.Rgba128BppFloat, associatedDisplayIndex: 7);
        const Direct3D9RenderTargetInitializationFlags flags = Direct3D9RenderTargetInitializationFlags.NeedDestinationAlpha;
        Assert.AreEqual(0, target.CreateRenderTargetBitmap(11, 13,
            new(Direct3D9IntermediateRenderTargetUsageFlags.ForBlending, MilBitmapWrapMode.Tile), flags, out var bitmap));
        Assert.IsNotNull(bitmap);
        using (bitmap)
        {
            Assert.AreEqual(new Direct3D9SoftwareRenderTargetBitmapCreationRequest(11, 13, MilPixelFormat.Prgba128BppFloat, 96, 96, 7, flags), bitmap.CreationRequest);
            Assert.AreEqual(0, bitmap.GetBitmap(out nint source));
            try
            {
                Assert.IsTrue(Abi.SoftwareBitmap.IsOwnMilBitmap(source));
                var data = (Abi.SoftwareBitmap.Bitmap*)(source - sizeof(nint));
                Assert.AreEqual((11u, 13u, 96d, 96d, 128u, 2),
                    (data->Width, data->Height, data->DpiX, data->DpiY, data->BitsPerPixel, data->References));
                bitmap.Dispose();
                Assert.AreEqual(1, data->References);
            }
            finally { Direct3D9Factory.Release(source); }
        }
    }

    [TestMethod]
    public unsafe void WhenSoftwareIntermediateRenderTargetIsNotForBlendingThenTargetFormatIsPreserved()
    {
        using var target = CreateIntermediateRenderTarget(MilPixelFormat.Bgra32Bpp);
        Assert.AreEqual(0, target.CreateRenderTargetBitmap(3, 4,
            new(Direct3D9IntermediateRenderTargetUsageFlags.ForUseIn3D, MilBitmapWrapMode.Extend), default, out var bitmap));
        Assert.IsNotNull(bitmap);
        using (bitmap)
        {
            Assert.AreEqual(0, bitmap.GetBitmapSource(out nint source));
            try
            {
                int format = 0;
                Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int*, int>)(*(void***)source)[4])(source, &format));
                Assert.AreEqual(MilPixelFormat.Bgra32Bpp, (MilPixelFormat)format);
            }
            finally { Direct3D9Factory.Release(source); }
        }
    }

    [TestMethod]
    public void WhenIntermediateByteSizeOverflowsThenCreationReturnsTheBitmapError()
    {
        using var target = CreateIntermediateRenderTarget();
        int result = target.CreateRenderTargetBitmap(65536, 65536, default, default, out var bitmap);
        Assert.AreEqual((unchecked((int)0x80070216), null), (result, bitmap));
    }

    [TestMethod]
    [DataRow(0u, 4u)]
    [DataRow(3u, 0u)]
    public void WhenIntermediateHasZeroExtentThenOutputRemainsEmpty(uint width, uint height)
    {
        using var target = CreateIntermediateRenderTarget();
        int result = target.CreateRenderTargetBitmap(width, height, default, default, out var bitmap);
        Assert.AreEqual((Direct3D9Factory.InvalidArgumentHResult, null), (result, bitmap));
    }

    [TestMethod]
    public void WhenIntermediateCreationFailsThenTheSameSurfaceCanRetry()
    {
        using var target = CreateIntermediateRenderTarget();
        Assert.AreEqual(Direct3D9Factory.InvalidArgumentHResult, target.CreateRenderTargetBitmap(0, 4, default, default, out _));
        int result = target.CreateRenderTargetBitmap(3, 4, default, default, out var bitmap);
        using (bitmap)
        {
            Assert.AreEqual(0, result);
            Assert.IsNotNull(bitmap);
        }
    }

    [TestMethod]
    public unsafe void WhenSoftwareRenderTargetBitmapIsCreatedThenItOwnsInternalSurfaceUntilDisposed()
    {
        using SoftwareBitmapOwner owner = new();
        Direct3D9SoftwareRenderTargetBitmap target = new(owner.Mil);
        Assert.AreEqual(2, owner.Bitmap->References);

        target.Dispose();
        target.Dispose();

        Assert.AreEqual(1, owner.Bitmap->References);
    }

    [TestMethod]
    public unsafe void WhenSoftwareRenderTargetBitmapSourcesAreRequestedThenEachResultOwnsAReference()
    {
        using SoftwareBitmapOwner owner = new();
        using Direct3D9SoftwareRenderTargetBitmap target = new(owner.Mil);

        int sourceResult = target.GetBitmapSource(out nint source);
        int cacheableResult = target.GetCacheableBitmapSource(out nint cacheable);
        int bitmapResult = target.GetBitmap(out nint bitmap);
        target.Dispose();
        try
        {
            Assert.AreEqual(
                (0, 0, 0, owner.Mil, owner.Mil, owner.Mil, 4),
                (sourceResult, cacheableResult, bitmapResult, source, cacheable, bitmap, owner.Bitmap->References));
        }
        finally
        {
            Direct3D9Factory.Release(source);
            Direct3D9Factory.Release(cacheable);
            Direct3D9Factory.Release(bitmap);
        }
        Assert.AreEqual(1, owner.Bitmap->References);
    }

    [TestMethod]
    public unsafe void WhenSoftwareRenderTargetBitmapIsDisposedThenQueriesThrowWithoutAddingReferences()
    {
        using SoftwareBitmapOwner owner = new();
        Direct3D9SoftwareRenderTargetBitmap target = new(owner.Mil);
        target.Dispose();

        Assert.ThrowsExactly<ObjectDisposedException>(() => target.GetBitmapSource(out _));
        Assert.ThrowsExactly<ObjectDisposedException>(() => target.GetCacheableBitmapSource(out _));
        Assert.ThrowsExactly<ObjectDisposedException>(() => target.GetBitmap(out _));
        Assert.AreEqual(1, owner.Bitmap->References);
    }

    [TestMethod]
    public void WhenBitmapLockSucceedsWithNullPixelsThenUnexpectedFailureIsReturnedBeforeRasterizerAndUnlock()
    {
        var calls = Source.Calls;
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(null!, 16));
        int result = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        Assert.AreEqual(
            (Direct3D9Factory.UnexpectedHResult, string.Empty),
            (result, string.Join('|', calls)));
    }

    [TestMethod]
    [DataRow(15, 48)]
    [DataRow(16, 47)]
    public void WhenBitmapLockedTargetLayoutIsInvalidThenValidationFailureIsReturnedBeforeRasterizerAndUnlock(
        int stride,
        int bufferLength)
    {
        var calls = Source.Calls;
        using var renderTarget = new Direct3D9SoftwareRenderTargetSurface(4, 3, _buffer = new(new byte[bufferLength], stride));
        int result = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        Assert.AreEqual(
            (Direct3D9Factory.InvalidArgumentHResult, string.Empty),
            (result, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenStagedTargetBitmapSucceedsThenLockIsReleasedOnceAfterRasterizer()
    {
        using var renderTarget = CreateStagedLockRenderTarget();
        Source.Buffer = _buffer;
        int result = DrawBitmap(renderTarget, new(-2, 1, 3, 5));

        Assert.AreEqual((0, new Direct3D9SurfaceRect(0, 1, 3, 3), true, false),
            (result, renderTarget.GetCurrentClip(), Source.LockedDuringRead, _buffer.IsLocked));
    }

    [TestMethod]
    [DataRow(Direct3D9Factory.NonInvertibleMatrixHResult)]
    [DataRow(Direct3D9Factory.BadNumberHResult)]
    public void WhenStagedTargetBitmapCannotRenderThenInstructionIsConsumedAndLockIsReleasedOnce(int noRenderResult)
    {
        var calls = Source.Calls;
        using var renderTarget = CreateStagedLockRenderTarget();
        Source.CopyResult = noRenderResult;
        int result = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        Assert.AreEqual((0, "Rasterizer", false), (result, string.Join('|', calls), _buffer.IsLocked));
    }

    [TestMethod]
    public void WhenStagedTargetClearSucceedsThenLockIsReleasedOnce()
    {
        using var renderTarget = CreateStagedLockRenderTarget();

        int result = renderTarget.Clear(new MilColorF(1f, 0f, 0f, 0f));

        Assert.AreEqual((0, false, "000000FF"), (result, _buffer.IsLocked, Convert.ToHexString(_buffer.Pixels, 0, 4)));
    }

    [TestMethod]
    public void WhenStagedTargetPathSucceedsThenLockIsReleasedOnceAfterRasterizer()
    {
        using var renderTarget = CreateStagedLockRenderTarget();
        int result = renderTarget.DrawPath(Context(), null, GradientTexture.CreateConstant(0xff123456));
        Assert.AreEqual((0, 0xff123456u, false), (result, BitConverter.ToUInt32(_buffer.Pixels), _buffer.IsLocked));
    }

    [TestMethod]
    public void WhenStagedTargetGlyphsSucceedThenLockIsReleasedOnceAfterRasterizer()
    {
        using var renderTarget = CreateStagedLockRenderTarget();
        int result = DrawSolidGlyphs(renderTarget);
        Assert.AreEqual((0, false), (result, _buffer.IsLocked));
    }

    [TestMethod]
    public void WhenStagedTargetBeginsThreeDThenLockRemainsAcquiredUntilEndThreeD()
    {
        List<string> calls = [];
        Direct3D9Software3DSurface software3DSurface = CreateSoftware3DSurface(new byte[48], calls);
        Direct3D9SoftwareRenderTargetSurface renderTarget = CreateStagedLockRenderTarget(
            createSoftware3DSurface: (out Direct3D9Software3DSurface? surface) =>
            {
                calls.Add("Create");
                surface = software3DSurface;
                return 0;
            });

        QueueResource(calls);
        int beginResult = renderTarget.Begin3D(new Direct3D9SurfaceRect(0, 0, 4, 3), useZBuffer: true, z: 0.5f);
        Assert.IsTrue(_buffer.IsLocked);
        bool in3DAfterBegin = renderTarget.In3D;
        Assert.IsTrue(_buffer.IsLocked);
        string callsAfterBegin = string.Join('|', calls);
        QueueResource(calls);
        int drawResult = renderTarget.DrawMesh3D(() =>
        {
            calls.Add("Draw");
            return 0;
        });
        Assert.IsTrue(_buffer.IsLocked);
        Assert.IsTrue(_buffer.IsLocked);
        string callsAfterDraw = string.Join('|', calls);
        QueueResource(calls);
        int endResult = renderTarget.End3D();

        Assert.AreEqual(
            (0, 0, 0, true, false,
                "Create|Ensure|SurfaceLock:0,0,4,3|SurfaceUnlock|Depth:0.5:True|Cleanup",
                "Create|Ensure|SurfaceLock:0,0,4,3|SurfaceUnlock|Depth:0.5:True|Cleanup|Draw|Cleanup",
                "Create|Ensure|SurfaceLock:0,0,4,3|SurfaceUnlock|Depth:0.5:True|Cleanup|Draw|Cleanup|EndSurface|SurfaceLock:0,0,4,3|SurfaceUnlock|Cleanup"),
            (beginResult, drawResult, endResult, in3DAfterBegin, _buffer.IsLocked,
                callsAfterBegin, callsAfterDraw, string.Join('|', calls)));
    }

    [TestMethod]
    public void WhenAnotherSurfaceOwnsBufferThenFailedClearPreservesItsLock()
    {
        Direct3D9SoftwarePixelBuffer buffer = new(CreatePixels(), 16);
        using Direct3D9SoftwareRenderTargetSurface other = new(4, 3, buffer);
        MilColorF color = new(1f, 1f, 1f, 1f);
        using Direct3D9SoftwareRenderTargetSurface drawing = new(4, 3, buffer);
        Source.Buffer = buffer;
        Source.CompetingTarget = other;
        int drawResult = DrawBitmap(drawing, new(0, 0, 4, 3));
        Assert.AreEqual(Direct3D9Factory.WgxInvalidCallHResult, Source.CompetingClearResult);
        Assert.IsTrue(Source.LockedDuringRead);

        Assert.AreEqual((0, false, 0), (drawResult, buffer.IsLocked, other.Clear(color)));
    }

    [TestMethod]
    public void WhenStrideIsTooSmallThenLockIsReleasedAndSmallerTargetCanRetry()
    {
        Direct3D9SoftwarePixelBuffer buffer = new(CreatePixels(), 12);
        using Direct3D9SoftwareRenderTargetSurface renderTarget = new(4, 3, buffer);

        int result = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        Assert.AreEqual((Direct3D9Factory.InvalidArgumentHResult, false), (result, buffer.IsLocked));
        Assert.AreEqual(0, renderTarget.Resize(3, 3));
        Assert.AreEqual(0, renderTarget.Clear(new MilColorF(1, 1, 1, 1)));
        Assert.IsFalse(buffer.IsLocked);
    }

    [TestMethod]
    public void WhenBitmapLockConflictsThenOwnerRetainsLockUntilRetry()
    {
        var calls = Source.Calls;
        using var renderTarget = CreateStagedLockRenderTarget();
        Assert.AreEqual(0, _buffer.Lock());
        int firstResult = DrawBitmap(renderTarget, new(0, 0, 4, 3));
        Assert.IsTrue(_buffer.IsLocked);
        _buffer.Unlock();
        int secondResult = DrawBitmap(renderTarget, new(0, 0, 4, 3));

        Assert.AreEqual(
            (Direct3D9Factory.WgxInvalidCallHResult, 0, "Rasterizer", false),
            (firstResult, secondResult, string.Join('|', calls), _buffer.IsLocked));
    }

    [TestMethod]
    [DataRow(0x0c)]
    [DataRow(0x0f)]
    [DataRow(0x10)]
    public unsafe void WhenSoftwareRenderTargetBitmapHasNoMediaControlThenSourcesSkipWriteLock(int format)
    {
        using SoftwareBitmapOwner owner = new(format);
        using Direct3D9SoftwareRenderTargetBitmap target = new(owner.Mil);
        uint token = Direct3D9Bitmap.GetUniquenessToken(owner.Mil);

        int result = target.GetBitmapSource(out nint source);
        int cachedResult = target.GetCacheableBitmapSource(out nint cached);
        try
        {
            Assert.AreEqual((0, 0, owner.Mil, owner.Mil), (result, cachedResult, source, cached));
            Assert.AreEqual((0, token), (owner.Bitmap->Locks, Direct3D9Bitmap.GetUniquenessToken(owner.Mil)));
        }
        finally
        {
            Direct3D9Factory.Release(source);
            Direct3D9Factory.Release(cached);
        }
    }


    [TestMethod]
    public unsafe void WhenSoftwareRenderTargetBitmapIsAlreadyLockedThenSourcePreservesTheExistingLock()
    {
        using SoftwareBitmapOwner owner = new();
        using Direct3D9SoftwareRenderTargetBitmap target = new(owner.Mil);
        Assert.AreEqual(0, Direct3D9Bitmap.LockEntireBitmap(owner.Mil, null, MilBitmapLockFlags.Write, out nint bitmapLock));
        try
        {
            int locks = owner.Bitmap->Locks;
            int result = target.GetBitmapSource(out nint source);
            try
            {
                Assert.AreEqual((0, owner.Mil, locks), (result, source, owner.Bitmap->Locks));
            }
            finally { Direct3D9Factory.Release(source); }
        }
        finally { Direct3D9Factory.Release(bitmapLock); }
        Assert.AreEqual(0, owner.Bitmap->Locks);
    }

    [TestMethod]
    [DataRow(0x0c)]
    [DataRow(0x0f)]
    [DataRow(0x10)]
    public unsafe void WhenSoftwareRenderTargetBitmapHasNoMediaControlThenSourcePreservesPixels(int format)
    {
        using SoftwareBitmapOwner owner = new(format);
        using Direct3D9SoftwareRenderTargetBitmap target = new(owner.Mil);
        Span<byte> pixels = new(owner.Bitmap->Pixels, (int)owner.Bitmap->Size);
        pixels.Fill(0x75);

        int result = target.GetBitmapSource(out nint source);
        try
        {
            Assert.AreEqual((0, owner.Mil), (result, source));
            Assert.IsFalse(pixels.ContainsAnyExcept((byte)0x75));
        }
        finally { Direct3D9Factory.Release(source); }
    }

    private static GeneratedGlyphAlpha RedSubpixel() => GeneratedGlyphAlpha.FromTexture([255, 0, 0], new(0, 0, 1, 1));

    internal static int DrawSolidGlyphs(Direct3D9SoftwareRenderTargetSurface target)
    {
        nint realizer = Abi.NativeImmediateSolidRealization.Create(new MilColorF(1, 1, 1, 1));
        try { return target.DrawGlyphs(new(0, 0, 4, 3), realizer, 0, 0, 0, RedSubpixel()); }
        finally { Abi.NativeImmediateSolidRealization.ReleaseOwner(realizer); }
    }

    private sealed unsafe class SoftwareBitmapOwner : IDisposable
    {
        internal SoftwareBitmapOwner(int formatCode = 0x10)
        {
            Guid format = new($"6fddc324-4e03-4bfe-b185-3d77768dc9{formatCode:x2}");
            Assert.AreEqual(0, Abi.SoftwareBitmap.Create(2, 2, 96, 96, format, out nint bitmap));
            Bitmap = (Abi.SoftwareBitmap.Bitmap*)bitmap;
        }

        internal Abi.SoftwareBitmap.Bitmap* Bitmap { get; }
        internal nint Mil => (nint)(&Bitmap->MilVtable);

        public void Dispose() => Direct3D9Factory.Release((nint)Bitmap);
    }

    private sealed unsafe class FakeSoftwareVideoBitmapSource : IDisposable
    {
        private nint _memory;
        internal List<string> Calls { get; } = [];
        internal int BeginResult { get; set; }
        internal bool EmptyFrame { get; set; }
        internal int SizeResult { get; set; }
        internal int FormatResult { get; set; }
        internal int CopyResult { get; set; }
        internal nint Renderer => _memory + 2 * sizeof(nint);
        internal Direct3D9SoftwarePixelBuffer? Buffer { get; set; }
        internal bool LockedDuringRead { get; private set; }
        internal int? CompetingClearResult { get; private set; }
        internal Direct3D9SoftwareRenderTargetSurface? CompetingTarget { get; set; }

        internal FakeSoftwareVideoBitmapSource()
        {
            _memory = (nint)NativeMemory.AllocZeroed((nuint)sizeof(nint) * 20);
            void** memory = (void**)_memory;
            void** vtable = memory + 6;
            memory[0] = vtable;
            memory[1] = memory[3] = (void*)GCHandle.ToIntPtr(GCHandle.Alloc(this));
            vtable[1] = (delegate* unmanaged[Stdcall]<void***, uint>)&AddRef;
            vtable[2] = (delegate* unmanaged[Stdcall]<void***, uint>)&Release;
            vtable[3] = (delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)&GetSize;
            vtable[4] = (delegate* unmanaged[Stdcall]<nint, MilPixelFormat*, int>)&GetFormat;
            vtable[7] = (delegate* unmanaged[Stdcall]<nint, nint, uint, uint, uint*, int>)&CopyPixels;
            void** renderer = memory + 14;
            memory[2] = renderer;
            renderer[4] = (delegate* unmanaged[Stdcall]<nint, nint, nint*, int>)&Begin;
            renderer[5] = (delegate* unmanaged[Stdcall]<nint, int>)&End;
        }

        private static FakeSoftwareVideoBitmapSource Owner(nint self) =>
            (FakeSoftwareVideoBitmapSource)GCHandle.FromIntPtr(((nint*)self)[1]).Target!;

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
        private static int Begin(nint self, nint device, nint* source)
        {
            var owner = Owner(self);
            owner.Calls.Add($"Begin:{device}");
            *source = owner.EmptyFrame ? 0 : owner.Pointer;
            return owner.BeginResult;
        }

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
        private static int End(nint self)
        {
            Owner(self).Calls.Add("End");
            return Direct3D9Factory.InvalidCallHResult;
        }

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
        private static int GetSize(nint self, uint* width, uint* height)
        {
            *width = 4;
            *height = 3;
            var owner = Owner(self);
            owner.LockedDuringRead = owner.Buffer?.IsLocked == true;
            return owner.SizeResult;
        }

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
        private static int GetFormat(nint self, MilPixelFormat* format)
        {
            var owner = Owner(self);
            owner.Calls.Add("Rasterizer");
            owner.CompetingClearResult = owner.CompetingTarget?.Clear(new MilColorF(1, 1, 1, 1));
            owner.LockedDuringRead = owner.Buffer?.IsLocked == true;
            *format = MilPixelFormat.Pbgra32Bpp;
            return owner.FormatResult;
        }

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
        private static int CopyPixels(nint self, nint region, uint stride, uint size, uint* pixels)
        {
            new Span<uint>(pixels, (int)size / 4).Fill(0xff123456);
            return Owner(self).CopyResult;
        }

        internal int AddRefCount => checked((int) ((nint*) _memory)[4]);

        internal int ReleaseCount => checked((int) ((nint*) _memory)[5]);

        internal nint Pointer => _memory;

        public void Dispose()
        {
            if (_memory == 0)
            {
                return;
            }

            GCHandle.FromIntPtr(((nint*) _memory)[1]).Free();
            NativeMemory.Free((void*) _memory);
            _memory = 0;
        }

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
        private static uint AddRef(void*** instance)
        {
            ((nint*) instance)[4]++;
            return 2;
        }

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
        private static uint Release(void*** instance)
        {
            ((nint*) instance)[5]++;
            Owner((nint)instance).Calls.Add("Release");
            return 1;
        }
    }

    private static string FormatRow(byte[] pixels, int offset) => FormatPixels(pixels, offset, 16);

    private static string FormatPixels(byte[] pixels, int offset, int byteCount)
    {
        return string.Join('-', Enumerable.Range(0, byteCount / 4).Select(index => Convert.ToHexString(pixels, offset + (index * 4), 4)));
    }

    private Direct3D9SoftwareRenderTargetSurface CreateStagedLockRenderTarget(
        Direct3D9CreateSoftware3DSurface? createSoftware3DSurface = null)
    {
        return new Direct3D9SoftwareRenderTargetSurface(
            width: 4,
            height: 3,
            buffer: _buffer = new(CreatePixels(), 16),
            createSoftware3DSurface: createSoftware3DSurface);
    }

    private static Direct3D9SoftwareRenderTargetSurface CreateIntermediateRenderTarget(
        MilPixelFormat pixelFormat = MilPixelFormat.Pbgra32Bpp,
        uint? associatedDisplayIndex = null)
    {
        return new Direct3D9SoftwareRenderTargetSurface(
            width: 4,
            height: 3,
            buffer: new(CreatePixels(), 16),
            pixelFormat: pixelFormat,
            associatedDisplayIndex: associatedDisplayIndex);
    }

    private Direct3D9SoftwareRenderTargetSurface CreateRenderTarget(
        byte[] target,
        List<string> calls,
        Direct3D9CreateSoftware3DSurface? createSurface = null)
    {
        return new Direct3D9SoftwareRenderTargetSurface(
            width: 4,
            height: 3,
            buffer: _buffer = new(target, 16),
            createSurface);
    }

    private Direct3D9Software3DSurface CreateSoftware3DSurface(
        byte[] surfacePixels,
        List<string> calls,
        Func<float, bool, int>? begin3D = null)
    {
        return new Direct3D9Software3DSurface(
            width: 4,
            height: 3,
            MilPixelFormat.Pbgra32Bpp,
            ensureSurface: () =>
            {
                calls.Add("Ensure");
                return 0;
            },
            lockSurface: (Direct3D9SurfaceRect bounds, out Direct3D9LockedPixelBuffer lockedBuffer) =>
            {
                calls.Add($"SurfaceLock:{bounds.Left},{bounds.Top},{bounds.Right},{bounds.Bottom}");
                lockedBuffer = new Direct3D9LockedPixelBuffer(
                    surfacePixels,
                    bounds.Top * 16 + bounds.Left * 4,
                    16);
                return 0;
            },
            unlockSurface: () =>
            {
                calls.Add("SurfaceUnlock");
                return 0;
            },
            begin3DInternal: begin3D ?? ((z, useZBuffer) =>
            {
                calls.Add($"Depth:{z}:{useZBuffer}");
                return 0;
            }),
            end3D: () =>
            {
                calls.Add("EndSurface");
                return 0;
            },
            blendWithSoftwareTarget: (_, _) => 0,
            device: Device);
    }

    private static byte[] CreatePixels()
    {
        return Enumerable.Range(0, 4 * 3 * 4).Select(value => (byte) (value + 1)).ToArray();
    }
}
