using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Silk.NET.Direct3D9;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

internal sealed unsafe class Direct3D9RegistrationTestObjects : IDisposable
{
    private struct Native
    {
        internal void** Table;
        internal nint Owner;
    }

    internal Direct3D9Objects Objects { get; }
    internal List<string> Events { get; } = [];
    internal int Result { get; init; }
    internal int Count { get; private set; }
    internal uint AdapterCount { get; init; } = 4;
    internal Displaymode Mode { get; init; }
    internal int ModeResult { get; init; }
    internal int ModeQueries { get; private set; }
    internal Caps9 Capabilities { get; init; }
    internal int CapsResult { get; init; }
    internal (uint Adapter, Devtype Type)? CapsQuery { get; private set; }
    internal int TypeResult { get; init; }
    internal (Format Display, Format Target) Formats { get; private set; }

    internal Direct3D9RegistrationTestObjects()
    {
        Native* native = (Native*) NativeMemory.AllocZeroed((nuint) (sizeof(Native) + sizeof(nint) * 17));
        native->Owner = GCHandle.ToIntPtr(GCHandle.Alloc(this));
        native->Table = (void**) (native + 1);
        native->Table[2] = (void*) (delegate* unmanaged[Stdcall]<Native*, uint>) &Release;
        native->Table[3] = (void*) (delegate* unmanaged[Stdcall]<Native*, nint, int>) &Register;
        native->Table[4] = (delegate* unmanaged[Stdcall]<Native*, uint>)&GetAdapterCount;
        native->Table[8] = (delegate* unmanaged[Stdcall]<Native*, uint, Displaymode*, int>)&GetMode;
        native->Table[9] = (delegate* unmanaged[Stdcall]<Native*, uint, Devtype, Format, Format, int, int>)&CheckType;
        native->Table[14] = (delegate* unmanaged[Stdcall]<Native*, uint, Devtype, Caps9*, int>)&GetCaps;
        Objects = new(new SafeFileHandle(1, false), (IDirect3D9*) native, null,
            new Direct3D9SoftwareRasterizerLoader(_ => new SafeFileHandle(1, false), (_, _) => 42));
    }

    private static Direct3D9RegistrationTestObjects Owner(Native* self) =>
        (Direct3D9RegistrationTestObjects)GCHandle.FromIntPtr(self->Owner).Target!;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint GetAdapterCount(Native* self) => Owner(self).AdapterCount;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int GetMode(Native* self, uint adapter, Displaymode* mode)
    {
        var owner = Owner(self);
        owner.ModeQueries++;
        owner.Events.Add($"mode:{adapter}");
        *mode = owner.Mode;
        return owner.ModeResult;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int CheckType(Native* self, uint adapter, Devtype type, Format display, Format target, int windowed)
    {
        var owner = Owner(self);
        owner.Formats = (display, target);
        owner.Events.Add($"check:{adapter}");
        return owner.TypeResult;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int GetCaps(Native* self, uint adapter, Devtype type, Caps9* caps)
    {
        var owner = Owner(self);
        owner.CapsQuery = (adapter, type);
        *caps = owner.Capabilities;
        return owner.CapsResult;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int Register(Native* self, nint info)
    {
        var owner = Owner(self);
        owner.Count++;
        owner.Events.Add("register");
        return info == 42 ? owner.Result : Direct3D9Factory.InvalidCallHResult;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint Release(Native* self)
    {
        GCHandle.FromIntPtr(self->Owner).Free();
        NativeMemory.Free(self);
        return 0;
    }

    public void Dispose() => Objects.Dispose();
}
