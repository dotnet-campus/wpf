using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Direct3D9;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

internal sealed unsafe class Direct3D9StateTestDevice : IDisposable
{
    private struct NativeDevice
    {
        internal void** Vtable;
        internal nint Owner;
    }

    private NativeDevice* _native;
    internal List<string>? InitializationEvents { get; set; }
    internal int PixelShaderCreationResult { get; set; }

    internal static Direct3D9StateTestDevice CreateManaged(Direct3D9DeviceCreationParameters parameters,
        Action<Direct3D9Device> unusable, Action<Direct3D9Device> disposed, int failure = 0, int? getDcResult = null)
    {
        Caps9 caps = parameters.Capabilities;
        caps.DeviceType = parameters.DeviceType;
        caps.AdapterOrdinal = parameters.AdapterOrdinal;
        caps.MaxTextureBlendStages = Math.Max(2u, caps.MaxTextureBlendStages);
        caps.MaxSimultaneousTextures = Math.Max(2u, caps.MaxSimultaneousTextures);
        caps.PrimitiveMiscCaps |= D3D9.PmisccapsColorwriteenable;
        caps.SrcBlendCaps |= D3D9.PblendcapsZero | D3D9.PblendcapsOne | D3D9.PblendcapsSrcalpha | D3D9.PblendcapsInvdestalpha;
        caps.DestBlendCaps |= D3D9.PblendcapsZero | D3D9.PblendcapsOne | D3D9.PblendcapsInvsrccolor | D3D9.PblendcapsInvsrcalpha;
        return new(parameters: parameters with { Capabilities = caps }, unusable: unusable, disposed: disposed, getDcResult: getDcResult)
        {
            FailAtCall = failure < 0 ? 1 : 0, Failure = failure
        };
    }
    internal Direct3D9Device Device { get; }
    internal List<string> Calls { get; } = [];
    internal List<uint> Samplers { get; } = [];
    internal List<uint> Textures { get; } = [];
    internal List<uint> Streams { get; } = [];
    internal List<(Transformstatetype State, Matrix4x4 Matrix)> Transforms { get; } = [];
    internal Material9 Material { get; private set; }
    internal string? FailAt { get; set; }
    internal int Success { get; set; }
    internal int FailAtCall { get; set; }
    internal int Failure { get; set; } = Direct3D9Factory.GenericFailureHResult;
    internal List<(string State, uint Value)> States { get; } = [];
    internal bool ClipSetAtIndices { get; private set; }

    internal Direct3D9StateTestDevice(Caps9 capabilities = default,
        Direct3D9SetSamplerState? sampler = null,
        Direct3D9SetTextureStageState? textureStage = null,
        Direct3D9SetRenderState? render = null,
        Direct3D9SetDepthStencilSurface? depth = null,
        Direct3D9DeviceCreationParameters? parameters = null,
        Action<Direct3D9Device>? unusable = null, Action<Direct3D9Device>? disposed = null, int? getDcResult = null)
    {
        _native = (NativeDevice*) NativeMemory.AllocZeroed((nuint) (sizeof(NativeDevice) + 119 * sizeof(nint)));
        _native->Vtable = (void**) (_native + 1);
        _native->Owner = GCHandle.ToIntPtr(GCHandle.Alloc(this));
        _native->Vtable[2] = (void*) (delegate* unmanaged[Stdcall]<NativeDevice*, uint>) &Release;
        _native->Vtable[49] = (void*) (delegate* unmanaged[Stdcall]<NativeDevice*, Material9*, int>) &SetMaterial;
        _native->Vtable[57] = (void*) (delegate* unmanaged[Stdcall]<NativeDevice*, Renderstatetype, uint, int>) &SetRenderState;
        _native->Vtable[65] = (void*) (delegate* unmanaged[Stdcall]<NativeDevice*, uint, nint, int>) &SetTexture;
        _native->Vtable[67] = (void*) (delegate* unmanaged[Stdcall]<NativeDevice*, uint, Texturestagestatetype, uint, int>) &SetStage;
        _native->Vtable[69] = (void*) (delegate* unmanaged[Stdcall]<NativeDevice*, uint, Samplerstatetype, uint, int>) &SetSampler;
        _native->Vtable[92] = (void*) (delegate* unmanaged[Stdcall]<NativeDevice*, nint, int>) &SetVertex;
        _native->Vtable[106] = (void*) (delegate* unmanaged[Stdcall]<NativeDevice*, uint*, IDirect3DPixelShader9**, int>) &CreatePixelShader;
        _native->Vtable[107] = (void*) (delegate* unmanaged[Stdcall]<NativeDevice*, nint, int>) &SetPixel;
        try
        {
            Device = new Direct3D9Device((IDirect3DDevice9*) _native, null,
                parameters?.AdapterOrdinal ?? 0, parameters?.DeviceType ?? Devtype.Hal,
                parameters?.BehaviorFlags ?? 0, parameters?.PresentParameters ?? new PresentParameters(windowed: true),
                unusable, disposed, parameters?.Capabilities ?? capabilities, parameters?.DisplayMode ?? default,
                focusWindow: parameters?.FocusWindow ?? 0, adapterLuid: parameters?.AdapterLuid ?? 0,
                checkDepthStencilMatch: getDcResult.HasValue ? (_, _, _, _, _) => 0 : null,
                testLockableSwapChainForFormatTest: getDcResult.HasValue ? (_, status) =>
                {
                    status.TestGetDeviceContext(() => new Direct3D9SurfaceDeviceContextResult(getDcResult.Value, 0), _ => 0);
                    return 0;
                } : null,
                setRenderTargetForFormatTest: getDcResult.HasValue ? () => 0 : null,
                clearDepthStencilSurfaceForFormatTest: getDcResult.HasValue ? () => 0 : null,
                createLockableTextureForFormatTest: getDcResult.HasValue ? (_, _, _, _, _, _) => 0 : null,
                beginSceneForFormatTest: getDcResult.HasValue ? () => 0 : null,
                renderTextureForFormatTest: getDcResult.HasValue ? () => 0 : null,
                endSceneForFormatTest: getDcResult.HasValue ? () => 0 : null,
                setRenderState: render,
                setDepthStencilSurface: depth ?? (_ => Record("depth")),
                setTextureStageState: textureStage,
                setSamplerState: sampler,
                setTransform: (state, matrix) =>
                {
                    Transforms.Add((state, matrix));
                    return Record($"transform-{(uint) state}");
                },
                setStreamSource: (stream, buffer, offset, stride) =>
                {
                    Assert.IsTrue(buffer == null && offset == 0 && stride == 0);
                    Streams.Add(stream);
                    return Record($"stream-{stream}");
                },
                setIndices: SetIndices);
            Device.SetClipSet(true);
        }
        catch
        {
            FreeNative();
            throw;
        }
    }

    private int SetIndices(IDirect3DIndexBuffer9* indices)
    {
        Assert.IsTrue(indices == null);
        ClipSetAtIndices = Device.IsClipSet;
        return Record("indices");
    }

    private int Record(string call)
    {
        Calls.Add(call);
        if (call == "vertex-shader") InitializationEvents?.Add("level1");
        return call == FailAt || Calls.Count == FailAtCall ? Failure : Success;
    }

    private static Direct3D9StateTestDevice Owner(NativeDevice* self) =>
        (Direct3D9StateTestDevice) GCHandle.FromIntPtr(self->Owner).Target!;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int SetTexture(NativeDevice* self, uint stage, nint texture)
    {
        var owner = Owner(self);
        owner.Textures.Add(stage);
        return owner.Record(texture == 0 ? $"texture-{stage}" : "unexpected-texture");
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int SetVertex(NativeDevice* self, nint shader) => Owner(self).Record(shader == 0 ? "vertex-shader" : "unexpected-vertex");

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int SetPixel(NativeDevice* self, nint shader) => Owner(self).Record(shader == 0 ? "pixel-shader" : "unexpected-pixel");

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int SetSampler(NativeDevice* self, uint stage, Samplerstatetype state, uint value)
    {
        var owner = Owner(self);
        owner.Samplers.Add(stage);
        owner.States.Add(($"{state}-{stage}", value));
        return owner.Record($"sampler-{stage}");
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int SetStage(NativeDevice* self, uint stage, Texturestagestatetype state, uint value)
    {
        var owner = Owner(self);
        owner.States.Add(($"{state}-{stage}", value));
        return owner.Record($"{state}-{stage}");
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int SetRenderState(NativeDevice* self, Renderstatetype state, uint value)
    {
        var owner = (Direct3D9StateTestDevice) GCHandle.FromIntPtr(self->Owner).Target!;
        if (state == Renderstatetype.Zenable) owner.InitializationEvents?.Add("render-state");
        owner.States.Add((state.ToString(), value));
        return owner.Record(state.ToString());
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int SetMaterial(NativeDevice* self, Material9* material)
    {
        var owner = (Direct3D9StateTestDevice) GCHandle.FromIntPtr(self->Owner).Target!;
        owner.Material = *material;
        return owner.Record("material");
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int CreatePixelShader(NativeDevice* self, uint* function, IDirect3DPixelShader9** shader)
    {
        var owner = Owner(self);
        owner.InitializationEvents?.Add("create-pixel-shader");
        *shader = null;
        if (owner.PixelShaderCreationResult < 0) return owner.PixelShaderCreationResult;

        void** memory = (void**) NativeMemory.AllocZeroed(4, (nuint) sizeof(nint));
        *shader = (IDirect3DPixelShader9*) memory;
        (*shader)->LpVtbl = memory + 1;
        (*shader)->LpVtbl[2] = (void*) (delegate* unmanaged[Stdcall]<IDirect3DPixelShader9*, uint>) &ReleasePixelShader;
        return owner.PixelShaderCreationResult;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint ReleasePixelShader(IDirect3DPixelShader9* self)
    {
        NativeMemory.Free(self);
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint Release(NativeDevice* self)
    {
        Owner(self).FreeNative();
        return 0;
    }

    private void FreeNative()
    {
        GCHandle.FromIntPtr(_native->Owner).Free();
        NativeMemory.Free(_native);
        _native = null;
    }

    public void Dispose()
    {
        if (_native == null)
        {
            return;
        }

        Device.Dispose();
    }
}
