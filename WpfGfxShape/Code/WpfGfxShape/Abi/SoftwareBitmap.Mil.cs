using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WpfGfxShape.Core;

namespace WpfGfxShape.Abi;

internal static unsafe partial class SoftwareBitmap
{
    private static readonly Guid MilBitmapId = new("c46d6fde-0e59-4cfd-89b1-c935906dfbd9");
    private static readonly Guid MilSourceId = new("dd0bf622-0650-4a1e-b20f-4b4ab6edfca3");
    private static readonly Guid MilLockId = new("d5ec87d4-5fdc-4b77-a924-8c0ede170a2e");
    private static Bitmap* FromMil(nint self) => (Bitmap*)(self - sizeof(nint));
    private static BitmapLock* FromMilLock(nint self) => (BitmapLock*)(self - sizeof(nint));

    private static nint _milBitmapTable;

    private static class MilLockTable
    {
        internal static readonly void** Address = CreateMilLockTable();
    }

    internal static ref BitmapDirtyHistory GetDirtyHistory(nint bitmap) => ref FromMil(bitmap)->DirtyHistory;

    internal static bool IsOwnMilBitmap(nint bitmap)
    {
        nint table = Volatile.Read(ref _milBitmapTable);
        return table != 0 && *(nint*)bitmap == table;
    }

    internal static bool TryActivateDirtyHistory(nint bitmap)
    {
        if (!IsOwnMilBitmap(bitmap)) return false;
        FromMil(bitmap)->DirtyHistory.Activate();
        return true;
    }

    private static class BlackSourceTable
    {
        internal static readonly void** Value = CreateBlackSourceTable();
        internal static readonly void** Unknown = CreateBlackSourceUnknownTable();
    }

    internal static int CreateMilBitmap(uint width, uint height, double dpiX, double dpiY, MilPixelFormat format, out nint source)
    {
        Span<byte> bytes = stackalloc byte[16];
        new Guid("6fddc324-4e03-4bfe-b185-3d77768dc900").TryWriteBytes(bytes);
        bytes[15] = (byte)format;
        int result = Create(width, height, dpiX, dpiY, new Guid(bytes), out nint bitmap);
        source = result < 0 ? 0 : (nint)(&((Bitmap*)bitmap)->MilVtable);
        return result;
    }

    internal static int CreateBlackSource(uint width, uint height, out nint source)
    {
        source = 0;
        try
        {
            void** table = BlackSourceTable.Value;
            void** unknown = BlackSourceTable.Unknown;
            Bitmap* bitmap = (Bitmap*)NativeMemory.AllocZeroed((nuint)sizeof(Bitmap));
            bitmap->Vtable = unknown;
            bitmap->MilVtable = table;
            bitmap->References = 1;
            bitmap->Width = width;
            bitmap->Height = height;
            bitmap->BitsPerPixel = 32;
            // BGR32's fourth byte is ignored; zero pixels are opaque black.
            bitmap->Format = new Guid("6fddc324-4e03-4bfe-b185-3d77768dc90e");
            source = (nint)(&bitmap->MilVtable);
            return 0;
        }
        catch (OutOfMemoryException) { return OutOfMemory; }
    }

    private static void** CreateBlackSourceTable()
    {
        void** table = (void**)RuntimeHelpers.AllocateTypeAssociatedMemory(typeof(SoftwareBitmap), 8 * sizeof(nint));
        table[1] = (delegate* unmanaged[Stdcall]<nint, uint>)&MilAddRef;
        table[2] = (delegate* unmanaged[Stdcall]<nint, uint>)&MilRelease;
        table[3] = (delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)&MilSize;
        table[4] = (delegate* unmanaged[Stdcall]<nint, int*, int>)&MilFormat;
        table[5] = (delegate* unmanaged[Stdcall]<nint, double*, double*, int>)&MilResolution;
        table[0] = (delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)&QueryMilBlackSource;
        table[6] = (delegate* unmanaged[Stdcall]<nint, nint, int>)&CopyBlackSourcePalette;
        table[7] = (delegate* unmanaged[Stdcall]<nint, Direct3D9BitmapSourceRectangle*, uint, uint, byte*, int>)&CopyBlackSourcePixels;
        return table;
    }

    private static void** CreateBlackSourceUnknownTable()
    {
        void** table = (void**)RuntimeHelpers.AllocateTypeAssociatedMemory(typeof(SoftwareBitmap), 3 * sizeof(nint));
        table[0] = (delegate* unmanaged[Stdcall]<Bitmap*, Guid*, nint*, int>)&QueryBlackSourceUnknown;
        table[1] = (delegate* unmanaged[Stdcall]<Bitmap*, uint>)&AddRef;
        table[2] = (delegate* unmanaged[Stdcall]<Bitmap*, uint>)&Release;
        return table;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int QueryMilBlackSource(nint self, Guid* id, nint* output) => QueryBlackSource(FromMil(self), id, output);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int QueryBlackSourceUnknown(Bitmap* self, Guid* id, nint* output) => QueryBlackSource(self, id, output);

    private static int QueryBlackSource(Bitmap* self, Guid* id, nint* output)
    {
        if (output == null) return InvalidArgument;
        *output = 0;
        if (id == null) return PointerError;
        // CDummySource returns its CMILCOMBase identity for IUnknown.
        if (*id == UnknownId) *output = (nint)self;
        else if (*id == MilSourceId) *output = (nint)(&self->MilVtable);
        else return unchecked((int)0x80004002);
        Retain((nint)self);
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int CopyBlackSourcePalette(nint self, nint palette) => 0;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int CopyBlackSourcePixels(nint self, Direct3D9BitmapSourceRectangle* requested, uint stride, uint size, byte* pixels)
    {
        if (requested == null || pixels == null) return InvalidArgument;
        Bitmap* bitmap = FromMil(self);
        var rectangle = *requested;
        if (rectangle.X < 0 || rectangle.Y < 0 || rectangle.Width <= 0 || rectangle.Height <= 0
            || (long)rectangle.X + rectangle.Width > unchecked((int)bitmap->Width)
            || (long)rectangle.Y + rectangle.Height > unchecked((int)bitmap->Height))
            return InvalidArgument;

        const int valueOverflow = unchecked((int)0x80070216);
        const uint bitsPerPixel = 32;
        if ((uint)rectangle.Width > uint.MaxValue / bitsPerPixel) return valueOverflow;
        uint rowBytes = (uint)rectangle.Width * (bitsPerPixel / 8);
        if (stride < rowBytes) return InvalidArgument;
        ulong requiredSize = (ulong)(uint)(rectangle.Height - 1) * stride + rowBytes;
        if (requiredSize > uint.MaxValue) return valueOverflow;
        if (requiredSize > size) return unchecked((int)0x88982F8C);
        // The native DWORD-aligned stride calculation has a signed bit-count limit.
        if ((uint)rectangle.Width > (int.MaxValue - 7) / bitsPerPixel) return valueOverflow;

        for (int row = 0; row < rectangle.Height; row++)
            NativeMemory.Clear(pixels + (nuint)row * stride, rowBytes);
        return 0;
    }

    private static void** CreateMilTable()
    {
        void** t = (void**)RuntimeHelpers.AllocateTypeAssociatedMemory(typeof(SoftwareBitmap), 15 * sizeof(nint));
        t[0] = (delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)&MilQuery;
        t[1] = (delegate* unmanaged[Stdcall]<nint, uint>)&MilAddRef;
        t[2] = (delegate* unmanaged[Stdcall]<nint, uint>)&MilRelease;
        t[3] = (delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)&MilSize;
        t[4] = (delegate* unmanaged[Stdcall]<nint, int*, int>)&MilFormat;
        t[5] = (delegate* unmanaged[Stdcall]<nint, double*, double*, int>)&MilResolution;
        t[6] = (delegate* unmanaged[Stdcall]<nint, nint, int>)&MilCopyPalette;
        t[7] = (delegate* unmanaged[Stdcall]<nint, Direct3D9BitmapSourceRectangle*, uint, uint, byte*, int>)&MilCopyPixels;
        t[8] = (delegate* unmanaged[Stdcall]<nint, Direct3D9BitmapSourceRectangle*, uint, nint*, int>)&MilLock;
        t[9] = (delegate* unmanaged[Stdcall]<nint, nint, int>)&MilSetPalette;
        t[10] = (delegate* unmanaged[Stdcall]<nint, double, double, int>)&MilSetResolution;
        t[11] = (delegate* unmanaged[Stdcall]<nint, MilRectL*, int>)&MilDirty;
        t[12] = (delegate* unmanaged[Stdcall]<nint, Direct3D9BitmapRealizationRectangle**, uint*, uint*, byte>)&MilDirtyRects;
        t[13] = (delegate* unmanaged[Stdcall]<nint, int>)&MilSourceState;
        t[14] = (delegate* unmanaged[Stdcall]<nint, uint*, void>)&MilToken;
        return t;
    }

    private static void** CreateMilLockTable()
    {
        void** t = (void**)RuntimeHelpers.AllocateTypeAssociatedMemory(typeof(SoftwareBitmap), 7 * sizeof(nint));
        t[0] = (delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)&MilLockQuery;
        t[1] = (delegate* unmanaged[Stdcall]<nint, uint>)&MilLockAddRef;
        t[2] = (delegate* unmanaged[Stdcall]<nint, uint>)&MilLockRelease;
        t[3] = (delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)&MilLockSize;
        t[4] = (delegate* unmanaged[Stdcall]<nint, uint*, int>)&MilLockStride;
        t[5] = (delegate* unmanaged[Stdcall]<nint, uint*, byte**, int>)&MilLockData;
        t[6] = (delegate* unmanaged[Stdcall]<nint, int*, int>)&MilLockFormat;
        return t;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilQuery(nint self, Guid* id, nint* output) => ((delegate* unmanaged[Stdcall]<Bitmap*, Guid*, nint*, int>)&Query)(FromMil(self), id, output);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint MilAddRef(nint self) => ((delegate* unmanaged[Stdcall]<Bitmap*, uint>)&AddRef)(FromMil(self));
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint MilRelease(nint self) => ReleaseReference((nint)FromMil(self));
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilSize(nint self, uint* w, uint* h) => ((delegate* unmanaged[Stdcall]<Bitmap*, uint*, uint*, int>)&GetSize)(FromMil(self), w, h);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilFormat(nint self, int* format)
    {
        if (format == null) return InvalidArgument;
        *format = FormatCode(FromMil(self)->Format); return 0;
    }
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilResolution(nint self, double* x, double* y) => ((delegate* unmanaged[Stdcall]<Bitmap*, double*, double*, int>)&GetResolution)(FromMil(self), x, y);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilCopyPalette(nint self, nint palette) => ((delegate* unmanaged[Stdcall]<Bitmap*, nint, int>)&CopyPalette)(FromMil(self), palette);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilCopyPixels(nint self, Direct3D9BitmapSourceRectangle* r, uint stride, uint size, byte* pixels) => ((delegate* unmanaged[Stdcall]<Bitmap*, Direct3D9BitmapSourceRectangle*, uint, uint, byte*, int>)&CopyPixels)(FromMil(self), r, stride, size, pixels);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilLock(nint self, Direct3D9BitmapSourceRectangle* r, uint flags, nint* output)
    {
        if (output == null) return InvalidArgument;
        *output = 0;
        nint value = 0;
        int result = ((delegate* unmanaged[Stdcall]<Bitmap*, Direct3D9BitmapSourceRectangle*, uint, nint*, int>)&Lock)(FromMil(self), r, flags, &value);
        if (result >= 0) *output = (nint)(&((BitmapLock*)value)->MilVtable);
        return result;
    }
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilSetPalette(nint self, nint palette) => ((delegate* unmanaged[Stdcall]<Bitmap*, nint, int>)&SetPalette)(FromMil(self), palette);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilSetResolution(nint self, double x, double y) => ((delegate* unmanaged[Stdcall]<Bitmap*, double, double, int>)&SetResolution)(FromMil(self), x, y);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilDirty(nint self, MilRectL* r)
    {
        Bitmap* b = FromMil(self);
        return b->DirtyHistory.Add(r, b->Width, b->Height);
    }
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static byte MilDirtyRects(nint self, Direct3D9BitmapRealizationRectangle** rectangles, uint* count, uint* uniqueness) =>
        FromMil(self)->DirtyHistory.Query(rectangles, count, uniqueness);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilSourceState(nint self) => 0;
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static void MilToken(nint self, uint* token) { if (token != null) *token = FromMil(self)->DirtyHistory.Token; }
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilLockQuery(nint self, Guid* id, nint* output) => ((delegate* unmanaged[Stdcall]<BitmapLock*, Guid*, nint*, int>)&QueryLock)(FromMilLock(self), id, output);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint MilLockAddRef(nint self) => ((delegate* unmanaged[Stdcall]<BitmapLock*, uint>)&AddRefLock)(FromMilLock(self));
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint MilLockRelease(nint self) => ((delegate* unmanaged[Stdcall]<BitmapLock*, uint>)&ReleaseLock)(FromMilLock(self));
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilLockSize(nint self, uint* w, uint* h) => ((delegate* unmanaged[Stdcall]<BitmapLock*, uint*, uint*, int>)&GetLockSize)(FromMilLock(self), w, h);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilLockStride(nint self, uint* stride) => ((delegate* unmanaged[Stdcall]<BitmapLock*, uint*, int>)&GetStride)(FromMilLock(self), stride);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilLockData(nint self, uint* size, byte** pixels) => ((delegate* unmanaged[Stdcall]<BitmapLock*, uint*, byte**, int>)&GetData)(FromMilLock(self), size, pixels);
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int MilLockFormat(nint self, int* format)
    {
        if (format == null) return InvalidArgument;
        *format = FormatCode(FromMilLock(self)->Owner->Format); return 0;
    }
}
