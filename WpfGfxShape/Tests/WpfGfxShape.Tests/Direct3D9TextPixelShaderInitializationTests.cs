using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Silk.NET.Direct3D9;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
[DoNotParallelize]
[SupportedOSPlatform("windows5.1.2600")]
public sealed unsafe class Direct3D9TextPixelShaderInitializationTests
{
    private static int _releaseCount;
    private static int _failAtCall;
    private static readonly List<uint[]> CreatedBytecode = [];
    private static int _createPixelShaderCallCount;
    private static readonly nint[] PixelShadersToReturn = new nint[4];
    private static readonly uint[] ShaderVersions = new uint[4];

    [TestInitialize]
    public void Initialize()
    {
        _releaseCount = 0;
        _failAtCall = 0;
        CreatedBytecode.Clear();
        _createPixelShaderCallCount = 0;
        Array.Clear(PixelShadersToReturn);
        Array.Clear(ShaderVersions);
    }

    [TestMethod]
    [DataRow(0xFFFF0101u, false, 100u)]
    [DataRow(0xFFFF0101u, true, 104u)]
    [DataRow(0xFFFF0200u, false, 108u)]
    [DataRow(0xFFFF0200u, true, 112u)]
    public void WhenTextPixelShadersAreInitializedThenNativeResourceOrderIsUsed(
        uint pixelShaderVersion,
        bool useL8AlphaTexture,
        uint firstResourceId)
    {
        using FakeDeviceObject deviceObject = new();
        using FakePixelShaderObject first = new(0);
        using FakePixelShaderObject second = new(1);
        using FakePixelShaderObject third = new(2);
        using FakePixelShaderObject fourth = new(3);
        using Direct3D9Device device = CreateEligibleDevice(
            deviceObject.Device,
            pixelShaderVersion,
            useL8AlphaTexture ? Direct3D9GlyphAlphaTextureFormat.L8 : Direct3D9GlyphAlphaTextureFormat.A8);

        int result = device.InitializeTextPixelShadersFromResources();

        Assert.AreEqual((0, true, true, 4, 0),
            (result, device.IsTextPixelShaderInitialized, device.CanDrawText, CreatedBytecode.Count, _releaseCount));
        for (int index = 0; index < 4; index++)
        {
            Assert.IsTrue(Direct3D9TextPixelShaderResources.TryGetShaderBytecode(firstResourceId + (uint) index, out var expected));
            CollectionAssert.AreEqual(expected.ToArray(), CreatedBytecode[index]);
        }
        device.Dispose();
        Assert.AreEqual(4, _releaseCount);
    }

    [TestMethod]
    public void WhenTextPixelShadersAreInitializedFromResourcesThenBytecodeReachesNativeCreationAndShadersAreOwned()
    {
        using FakeDeviceObject deviceObject = new();
        using FakePixelShaderObject firstShader = new(0);
        using FakePixelShaderObject secondShader = new(1);
        using FakePixelShaderObject thirdShader = new(2);
        using FakePixelShaderObject fourthShader = new(3);
        using Direct3D9Device device = CreateEligibleDevice(
            deviceObject.Device,
            0xFFFF0200,
            Direct3D9GlyphAlphaTextureFormat.A8);

        int result = device.InitializeTextPixelShadersFromResources();
        bool initialized = device.IsTextPixelShaderInitialized;
        device.Dispose();

        Assert.AreEqual(
            (0, 4, "4294902272,4294902272,4294902272,4294902272", true, 4),
            (result, _createPixelShaderCallCount, string.Join(',', ShaderVersions), initialized, _releaseCount));
    }

    [TestMethod]
    public void WhenTextPixelShaderCreationFailsThenCreatedShadersAreReleasedAndFirstErrorIsReturned()
    {
        using FakeDeviceObject deviceObject = new();
        using FakePixelShaderObject first = new(0);
        using FakePixelShaderObject second = new(1);
        using Direct3D9Device device = CreateEligibleDevice(deviceObject.Device, 0xFFFF0200, Direct3D9GlyphAlphaTextureFormat.A8);
        _failAtCall = 3;

        int result = device.InitializeTextPixelShadersFromResources();

        Assert.AreEqual(
            (Direct3D9Factory.InvalidCallHResult, 3, 0, false, false),
            (result, _createPixelShaderCallCount, _releaseCount, device.IsTextPixelShaderInitialized, device.CanDrawText));
        device.Dispose();
        Assert.AreEqual(2, _releaseCount);
    }

    [TestMethod]
    public void WhenTextPixelShaderCreationFailsWithShaderThenTemporaryAndCreatedShadersAreReleased()
    {
        using FakeDeviceObject deviceObject = new();
        using FakePixelShaderObject first = new(0);
        using FakePixelShaderObject second = new(1);
        using FakePixelShaderObject temporary = new(2);
        using Direct3D9Device device = CreateEligibleDevice(deviceObject.Device, 0xFFFF0200, Direct3D9GlyphAlphaTextureFormat.A8);
        _failAtCall = 3;

        int result = device.InitializeTextPixelShadersFromResources();

        Assert.AreEqual(
            (Direct3D9Factory.InvalidCallHResult, 3, 1, false, false),
            (result, _createPixelShaderCallCount, _releaseCount, device.IsTextPixelShaderInitialized, device.CanDrawText));
        device.Dispose();
        Assert.AreEqual(3, _releaseCount);
    }

    [TestMethod]
    public void WhenTextPixelShaderInitializationIsIneligibleThenCreationIsSkipped()
    {
        using FakeDeviceObject deviceObject = new();
        using Direct3D9Device device = new(deviceObject.Device, null, 0, Devtype.Hal, 0, default);

        int result = device.InitializeTextPixelShadersFromResources();

        Assert.AreEqual(
            (Direct3D9Factory.GenericFailureHResult, 0, false, false),
            (result, _createPixelShaderCallCount, device.IsTextPixelShaderInitialized, device.CanDrawText));
    }

    private static Direct3D9Device CreateEligibleDevice(
        IDirect3DDevice9* devicePointer,
        uint pixelShaderVersion,
        Direct3D9GlyphAlphaTextureFormat alphaTextureFormat)
    {
        Caps9 capabilities = new()
        {
            PixelShaderVersion = pixelShaderVersion,
            MaxTextureBlendStages = 4,
            SrcBlendCaps = (uint) D3D9.PblendcapsBlendfactor
        };
        Direct3D9Device device = new(devicePointer, null, 0, Devtype.Hal, 0, default, capabilities: capabilities);
        device.UpdateTextureFormatSupport(new Direct3D9TextureFormatSupport(
            SupportsA8: alphaTextureFormat == Direct3D9GlyphAlphaTextureFormat.A8,
            SupportsP8: false,
            SupportsL8: alphaTextureFormat == Direct3D9GlyphAlphaTextureFormat.L8,
            default,
            default,
            default,
            default,
            default));
        device.InitializeTextRenderingPrerequisites(isHardwareTextDisabled: false);
        return device;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint ReleaseDevice(IDirect3DDevice9* self) => 0;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int CreatePixelShader(
        IDirect3DDevice9* self,
        uint* shaderFunction,
        IDirect3DPixelShader9** pixelShader)
    {
        int index = _createPixelShaderCallCount++;
        ShaderVersions[index] = shaderFunction[0];
        int length = 1;
        while (shaderFunction[length - 1] != 0x0000FFFFu) length++;
        CreatedBytecode.Add(new ReadOnlySpan<uint>(shaderFunction, length).ToArray());
        *pixelShader = (IDirect3DPixelShader9*) PixelShadersToReturn[index];
        return _createPixelShaderCallCount == _failAtCall ? Direct3D9Factory.InvalidCallHResult : 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint ReleasePixelShader(IDirect3DPixelShader9* self)
    {
        _releaseCount++;
        return 0;
    }

    private struct FakeDeviceObject : IDisposable
    {
        private nint _memory;
        internal IDirect3DDevice9* Device;

        public FakeDeviceObject()
        {
            const int vtableLength = 107;
            _memory = (nint) NativeMemory.AllocZeroed((nuint) sizeof(nint) * (vtableLength + 1));
            void** memory = (void**) _memory;
            Device = (IDirect3DDevice9*) memory;
            void** vtable = memory + 1;
            Device->LpVtbl = vtable;
            vtable[2] = (void*) (delegate* unmanaged[Stdcall]<IDirect3DDevice9*, uint>) &ReleaseDevice;
            vtable[106] = (void*) (delegate* unmanaged[Stdcall]<IDirect3DDevice9*, uint*, IDirect3DPixelShader9**, int>) &CreatePixelShader;
        }

        public void Dispose()
        {
            NativeMemory.Free((void*) _memory);
            _memory = 0;
            Device = null;
        }
    }

    private struct FakePixelShaderObject : IDisposable
    {
        private nint _memory;
        internal IDirect3DPixelShader9* PixelShader;

        internal FakePixelShaderObject(int index)
        {
            _memory = (nint) NativeMemory.AllocZeroed((nuint) sizeof(nint) * 4);
            void** memory = (void**) _memory;
            PixelShader = (IDirect3DPixelShader9*) memory;
            PixelShadersToReturn[index] = (nint) PixelShader;
            void** vtable = memory + 1;
            PixelShader->LpVtbl = vtable;
            vtable[2] = (void*) (delegate* unmanaged[Stdcall]<IDirect3DPixelShader9*, uint>) &ReleasePixelShader;
        }

        public void Dispose()
        {
            NativeMemory.Free((void*) _memory);
            _memory = 0;
            PixelShader = null;
        }
    }
}
