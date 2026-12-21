using System.Runtime.InteropServices;
using WpfGfxShape.Core;

namespace WpfGfxShape.Abi;

internal unsafe struct BitmapDirtyHistory
{
    private const int Capacity = 5;
    private const int InvalidArgument = unchecked((int)0x80070057);
    private const int OutOfMemory = unchecked((int)0x8007000E);

    private Direct3D9BitmapRealizationRectangle* _rectangles;
    private uint _count, _beforeFirst, _atLast;
    private bool _cacheInstalled, _restartOnNextAdd;

    private SpinLock _gate;
    private uint _token;
    private void* _softwareSlot;

    internal uint Token => Volatile.Read(ref _token);

    internal void Initialize() => _token = 1;

    // The caller holds a live MIL interface reference; only our own tables can identify the owner layout.
    internal static bool TryActivateForInstalledCache(nint bitmap) =>
        bitmap != 0 && (SoftwareBitmap.TryActivateDirtyHistory(bitmap) || WicBitmapAdapter.TryActivateDirtyHistory(bitmap));

    internal void Activate()
    {
        bool taken = false;
        try { _gate.Enter(ref taken); _cacheInstalled = true; }
        finally { if (taken) _gate.Exit(); }
    }

    internal void InstallSoftwareSlot(delegate*<void*> allocateSlot = null)
    {
        bool taken = false;
        try
        {
            _gate.Enter(ref taken);
            if (_softwareSlot != null) return;
            try { _softwareSlot = allocateSlot == null ? NativeMemory.Alloc(1) : allocateSlot(); }
            catch (OutOfMemoryException) { return; }
            if (_softwareSlot != null) _cacheInstalled = true;
        }
        finally { if (taken) _gate.Exit(); }
    }

    internal void AdvanceToken()
    {
        bool taken = false;
        try { _gate.Enter(ref taken); AdvanceTokenCore(); }
        finally { if (taken) _gate.Exit(); }
    }

    private void AdvanceTokenCore() => Volatile.Write(ref _token, _token == uint.MaxValue ? 1u : _token + 1);

    internal int FailAdd(int result)
    {
        bool taken = false;
        try { _gate.Enter(ref taken); return FailAddCore(result); }
        finally { if (taken) _gate.Exit(); }
    }

    private int FailAddCore(int result)
    {
        AdvanceTokenCore();
        _count = 0;
        return result;
    }

    internal int Add(MilRectL* rectangle, uint width, uint height)
    {
        bool taken = false;
        try { _gate.Enter(ref taken); return AddCore(rectangle, width, height); }
        finally { if (taken) _gate.Exit(); }
    }

    private int AddCore(MilRectL* rectangle, uint width, uint height)
    {
        if (rectangle != null && (rectangle->Left < 0 || rectangle->Top < 0
            || rectangle->Right <= rectangle->Left || rectangle->Bottom <= rectangle->Top
            || rectangle->Right > width || rectangle->Bottom > height))
        {
            return FailAddCore(InvalidArgument);
        }

        if (_cacheInstalled)
        {
            if (_restartOnNextAdd || _atLast != Token)
            {
                _count = 0;
                _restartOnNextAdd = false;
            }

            if (rectangle == null || (rectangle->Right - rectangle->Left == width
                && rectangle->Bottom - rectangle->Top == height))
            {
                _count = 0;
            }
            else
            {
                if (_count == 0) _beforeFirst = Token;
                var dirty = new Direct3D9BitmapRealizationRectangle((uint)rectangle->Left, (uint)rectangle->Top,
                    (uint)rectangle->Right, (uint)rectangle->Bottom);
                if (_count == 0 || !Contains(_rectangles[0], dirty))
                {
                    if (_count == Capacity)
                    {
                        while (_count > 1) _rectangles[0] = Union(_rectangles[0], _rectangles[--_count]);
                        _rectangles[0] = Union(_rectangles[0], dirty);
                    }
                    else
                    {
                        if (_rectangles == null)
                        {
                            try
                            {
                                _rectangles = (Direct3D9BitmapRealizationRectangle*)NativeMemory.Alloc(
                                    Capacity, (nuint)sizeof(Direct3D9BitmapRealizationRectangle));
                            }
                            catch (OutOfMemoryException)
                            {
                                return FailAddCore(OutOfMemory);
                            }
                        }

                        _rectangles[_count++] = dirty;
                    }
                }
            }
        }

        AdvanceTokenCore();
        _atLast = Token;
        return 0;
    }

    internal byte Query(Direct3D9BitmapRealizationRectangle** rectangles, uint* count, uint* token)
    {
        bool taken = false;
        try { _gate.Enter(ref taken); return QueryCore(rectangles, count, token); }
        finally { if (taken) _gate.Exit(); }
    }

    internal bool ReadSnapshot(uint previous, out IReadOnlyList<Direct3D9BitmapRealizationRectangle> rectangles, out uint token)
    {
        Span<Direct3D9BitmapRealizationRectangle> copy = stackalloc Direct3D9BitmapRealizationRectangle[Capacity];
        Direct3D9BitmapRealizationRectangle* borrowed;
        uint count;
        bool taken = false;
        bool valid;
        try
        {
            _gate.Enter(ref taken);
            valid = QueryCore(&borrowed, &count, &previous) != 0;
            new ReadOnlySpan<Direct3D9BitmapRealizationRectangle>(borrowed, (int)count).CopyTo(copy);
        }
        finally { if (taken) _gate.Exit(); }
        token = previous;
        rectangles = count == 0 ? [] : copy[..(int)count].ToArray();
        return valid;
    }

    private byte QueryCore(Direct3D9BitmapRealizationRectangle** rectangles, uint* count, uint* token)
    {
        if (rectangles == null || count == null || token == null) return 0;
        _restartOnNextAdd = true;
        uint previous = *token;
        *token = Token;
        if (previous == _beforeFirst && _atLast == Token && _count != 0)
        {
            *rectangles = _rectangles;
            *count = _count;
            return 1;
        }

        *rectangles = null;
        *count = 0;
        return previous == Token ? (byte)1 : (byte)0;
    }

    internal void Free()
    {
        NativeMemory.Free(_softwareSlot);
        NativeMemory.Free(_rectangles);
    }

    private static bool Contains(Direct3D9BitmapRealizationRectangle outer, Direct3D9BitmapRealizationRectangle inner) =>
        outer.Left <= inner.Left && outer.Top <= inner.Top && outer.Right >= inner.Right && outer.Bottom >= inner.Bottom;

    private static Direct3D9BitmapRealizationRectangle Union(Direct3D9BitmapRealizationRectangle a, Direct3D9BitmapRealizationRectangle b) =>
        new(Math.Min(a.Left, b.Left), Math.Min(a.Top, b.Top), Math.Max(a.Right, b.Right), Math.Max(a.Bottom, b.Bottom));
}
