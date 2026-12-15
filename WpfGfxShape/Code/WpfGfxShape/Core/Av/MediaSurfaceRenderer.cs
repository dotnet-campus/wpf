using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WpfGfxShape.Abi;

namespace WpfGfxShape.Core.Av;

internal sealed unsafe class MediaSurfaceRenderer
{
    private const int OutOfMemory = unchecked((int)0x8007000e);
    private static readonly Guid UnknownId = new("00000000-0000-0000-c000-000000000046");
    private static readonly Guid RendererId = new("90830ae8-7b8b-46bc-9854-1b256548a928");
    private static readonly nint Vtable = BuildVtable();
    private static readonly nint UnknownVtable = BuildUnknownVtable();

    [StructLayout(LayoutKind.Sequential)]
    private struct Identity
    {
        internal nint Table;
        internal nint UnknownTable;
        internal nint Root;
        internal int References;
    }

    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct ContentRectF(float X, float Y, float Width, float Height);

    private readonly IndependentMediaIdentity? _media;
    private readonly object? _generation;
    private readonly nint _blackSource;
    private readonly (uint Width, uint Height) _blackSize;
    private int _blackRefresh;
    private readonly object _gate = new();
    private readonly HashSet<nint> _callers = new();
    private SystemVideoSample? _frame;
    private nint _dummy;
    private (uint Width, uint Height) _dummySize;

    private MediaSurfaceRenderer(IndependentMediaIdentity? media, object? generation, nint blackSource, bool refresh)
    {
        _media = media;
        _generation = generation;
        _blackSource = blackSource;
        if (IsDummy)
        {
            uint width = 0, height = 0;
            _ = ((delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)(*(nint**)blackSource)[3])(blackSource, &width, &height);
            _blackSize = (width, height);
            _blackRefresh = refresh ? 1 : 0;
        }
        GCHandle root = GCHandle.Alloc(this);
        try
        {
            Identity* identity = (Identity*)NativeMemory.Alloc((nuint)sizeof(Identity));
            *identity = new Identity { Table = Vtable, UnknownTable = UnknownVtable, Root = GCHandle.ToIntPtr(root), References = 1 };
            Pointer = (nint)identity;
            if (IsDummy) Direct3D9Factory.AddRef(blackSource);
        }
        catch (OutOfMemoryException)
        {
            root.Free();
            throw;
        }
    }

    internal nint Pointer { get; }
    internal bool IsDummy => _media is null;

    internal static MediaSurfaceRenderer Create(IndependentMediaIdentity media, object generation)
        => new(media, generation, 0, false);

    internal static MediaSurfaceRenderer CreateDummy(nint blackSource, bool refresh)
        => new(null, null, blackSource, refresh);

    private (uint Width, uint Height) GetContentSize()
        => _media is null ? _blackSize : _media.GetSurfaceContentSize(_generation!);

    private static nint BuildVtable()
    {
        void** table = (void**)RuntimeHelpers.AllocateTypeAssociatedMemory(typeof(MediaSurfaceRenderer), 9 * sizeof(nint));
        table[0] = (delegate* unmanaged[Stdcall]<Identity*, Guid*, nint*, int>)&QueryInterface;
        table[1] = (delegate* unmanaged[Stdcall]<Identity*, uint>)&AddRef;
        table[2] = (delegate* unmanaged[Stdcall]<Identity*, uint>)&Release;
        table[3] = (delegate* unmanaged[Stdcall]<Identity*, nint, int, int, long*, int*, int>)&BeginComposition;
        table[4] = (delegate* unmanaged[Stdcall]<Identity*, nint, nint*, int>)&BeginRender;
        table[5] = (delegate* unmanaged[Stdcall]<Identity*, int>)&EndRender;
        table[6] = (delegate* unmanaged[Stdcall]<Identity*, nint, int>)&EndComposition;
        table[7] = (delegate* unmanaged[Stdcall]<Identity*, ContentRectF*, int>)&GetContentRectF;
        table[8] = (delegate* unmanaged[Stdcall]<Identity*, Direct3D9BitmapSourceRectangle*, int>)&GetContentRect;
        return (nint)table;
    }

    private static nint BuildUnknownVtable()
    {
        void** table = (void**)RuntimeHelpers.AllocateTypeAssociatedMemory(typeof(MediaSurfaceRenderer), 3 * sizeof(nint));
        table[0] = (delegate* unmanaged[Stdcall]<nint*, Guid*, nint*, int>)&QueryUnknown;
        table[1] = (delegate* unmanaged[Stdcall]<nint*, uint>)&AddRefUnknown;
        table[2] = (delegate* unmanaged[Stdcall]<nint*, uint>)&ReleaseUnknown;
        return (nint)table;
    }

    private static MediaSurfaceRenderer Target(Identity* self)
        => (MediaSurfaceRenderer)GCHandle.FromIntPtr(self->Root).Target!;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int QueryInterface(Identity* self, Guid* iid, nint* output) => Query(self, iid, output);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int QueryUnknown(nint* self, Guid* iid, nint* output) => Query((Identity*)(self - 1), iid, output);

    private static int Query(Identity* self, Guid* iid, nint* output)
    {
        if (output == null) return Direct3D9Factory.InvalidArgumentHResult;
        *output = 0;
        if (*iid != UnknownId && *iid != RendererId) return Direct3D9Factory.NoInterfaceHResult;
        Interlocked.Increment(ref self->References);
        *output = *iid == UnknownId && Target(self).IsDummy ? (nint)(&self->UnknownTable) : (nint)self;
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint AddRef(Identity* self) => (uint)Interlocked.Increment(ref self->References);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint AddRefUnknown(nint* self) => (uint)Interlocked.Increment(ref ((Identity*)(self - 1))->References);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint ReleaseUnknown(nint* self) => ReleaseReference((Identity*)(self - 1));

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint Release(Identity* self) => ReleaseReference(self);

    private static uint ReleaseReference(Identity* self)
    {
        int remaining = Interlocked.Decrement(ref self->References);
        if (remaining == 0)
        {
            // Media can drop its cache reference under its own lock. Only local bitmap leases are released here.
            MediaSurfaceRenderer renderer = Target(self);
            renderer._frame?.Dispose();
            Direct3D9Factory.Release(renderer._dummy);
            Direct3D9Factory.Release(renderer._blackSource);
            GCHandle.FromIntPtr(self->Root).Free();
            NativeMemory.Free(self);
        }
        return (uint)remaining;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int BeginComposition(Identity* self, nint caller, int displaySetChanged, int syncChannel,
        long* last, int* ready)
    {
        if (ready == null) return Direct3D9Factory.InvalidArgumentHResult;
        MediaSurfaceRenderer renderer = Target(self);
        if (renderer.IsDummy)
        {
            *ready = Interlocked.Exchange(ref renderer._blackRefresh, 0);
            return 0;
        }
        *ready = 0;
        return renderer.AcquireComposition(caller, last, ready);
    }

    private int AcquireComposition(nint caller, long* last, int* ready)
    {
        SystemVideoSample? acquired = null;
        try
        {
            bool joined;
            long? timestamp = null;
            lock (_gate)
            {
                joined = _callers.Count != 0;
                if (joined)
                {
                    _callers.Add(caller);
                    timestamp = _frame?.Timestamp;
                }
            }

            if (!joined)
            {
                // The media gate must never be acquired while holding the renderer gate.
                int hr = _media!.AcquireSurfaceFrame(_generation!, out acquired);
                if (hr < 0) return hr;
                lock (_gate)
                {
                    bool first = _callers.Count == 0;
                    _callers.Add(caller);
                    if (first)
                    {
                        _frame = acquired;
                        acquired = null;
                    }
                    timestamp = _frame?.Timestamp;
                }
            }

            if (timestamp is >= 0)
            {
                if (*last != timestamp.Value)
                {
                    *last = timestamp.Value;
                    *ready = 1;
                }
            }
            return 0;
        }
        catch (OutOfMemoryException) { return OutOfMemory; }
        finally { acquired?.Dispose(); }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int BeginRender(Identity* self, nint device, nint* output)
    {
        if (output == null) return Direct3D9Factory.InvalidArgumentHResult;
        *output = 0;
        // The software bitmap source does not use the caller's render device.
        return Target(self).GetBitmapSource(output);
    }

    private int GetBitmapSource(nint* output)
    {
        if (IsDummy) return ReturnBitmap(_blackSource, output);
        lock (_gate)
        {
            if (_frame is not null) return ReturnBitmap(_frame.Source, output);
        }

        // Without a video presenter, WMP returns the player's existing dummy source.
        nint audioBlackSource = _media!.AcquireAudioBlackSource(_generation!);
        if (audioBlackSource != 0)
        {
            *output = audioBlackSource;
            return 0;
        }

        // EVR supplies a black source at the content size when no sample is selected.
        var size = GetContentSize();
        lock (_gate)
        {
            if (_frame is not null) return ReturnBitmap(_frame.Source, output);
            if (_dummy == 0 || _dummySize != size)
            {
                int hr = SoftwareBitmap.CreateBlackSource(size.Width, size.Height, out nint next);
                if (hr < 0) return hr;
                Direct3D9Factory.Release(_dummy);
                _dummy = next;
                _dummySize = size;
            }
            return ReturnBitmap(_dummy, output);
        }
    }

    private static int ReturnBitmap(nint bitmap, nint* output)
    {
        Direct3D9Factory.AddRef(bitmap);
        *output = bitmap;
        return 0;
    }

    // The sample belongs to the composition pass, not to an individual render pass.
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int EndRender(Identity* self) => 0;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int EndComposition(Identity* self, nint caller)
    {
        MediaSurfaceRenderer renderer = Target(self);
        if (renderer.IsDummy) return 0;
        SystemVideoSample? frame;
        lock (renderer._gate)
        {
            renderer._callers.Remove(caller);
            if (renderer._callers.Count != 0) return 0;
            frame = renderer._frame;
            renderer._frame = null;
        }
        return frame?.Close() ?? 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int GetContentRectF(Identity* self, ContentRectF* output)
    {
        if (output == null) return Direct3D9Factory.InvalidArgumentHResult;
        MediaSurfaceRenderer renderer = Target(self);
        var (width, height) = renderer.GetContentSize();
        *output = new(0, 0, width, height);
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int GetContentRect(Identity* self, Direct3D9BitmapSourceRectangle* output)
    {
        if (output == null) return Direct3D9Factory.InvalidArgumentHResult;
        MediaSurfaceRenderer renderer = Target(self);
        var (width, height) = renderer.GetContentSize();
        *output = new(0, 0, unchecked((int)width), unchecked((int)height));
        return 0;
    }
}
