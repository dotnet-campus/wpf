using System.Globalization;
using System.Runtime.InteropServices;

namespace WpfGfxShape.Core;

internal sealed unsafe partial class PartitionDebugControl
{
    private const uint Version = 3;
    private const int MappingSize = 124;
    private const uint PageReadWrite = 0x04;
    private const uint FileMapReadWrite = 0x06;
    private const int ErrorAlreadyExists = 183;
    private readonly object _viewGate = new();
    private readonly TaskCompletionSource _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);

    internal Task Closed => _closed.Task;
    private nint _mapping;
    private ControlSection* _view;

    // The version-3 payload has 30 four-byte slots, including fields not consumed here.
    [StructLayout(LayoutKind.Explicit, Size = MappingSize)]
    private struct ControlSection
    {
        [FieldOffset(0)] internal uint Version;
        [FieldOffset(108)] internal int PrimitiveSoftwareFallbackDisabled;
    }

    internal bool IsPrimitiveSoftwareFallbackDisabled
    {
        get
        {
            // Do not take the composition lock from the render thread.
            lock (_viewGate)
                return _view != null && Volatile.Read(ref _view->PrimitiveSoftwareFallbackDisabled) != 0;
        }
    }

    internal static int TryCreate(out PartitionDebugControl? control)
    {
        control = null;
        var candidate = new PartitionDebugControl();
        string name = "wpfgfx_v0400-" + Environment.ProcessId.ToString(CultureInfo.InvariantCulture);
        nint mapping = CreateFileMappingW(-1, 0, PageReadWrite, 0, MappingSize, name);
        int error = Marshal.GetLastPInvokeError();
        if (mapping == 0) return HResultFromWin32(error);
        if (error == ErrorAlreadyExists)
        {
            CloseHandle(mapping);
            return unchecked((int)0x80004005);
        }

        var view = (ControlSection*)MapViewOfFile(mapping, FileMapReadWrite, 0, 0, 0);
        if (view == null)
        {
            error = Marshal.GetLastPInvokeError();
            CloseHandle(mapping);
            return HResultFromWin32(error);
        }

        new Span<byte>(view, MappingSize).Clear();
        Volatile.Write(ref view->Version, Version);
        candidate._mapping = mapping;
        candidate._view = view;
        control = candidate;
        return 0;
    }

    internal void Close()
    {
        lock (_viewGate)
        {
            if (_view == null) return;
            UnmapViewOfFile((nint)_view);
            CloseHandle(_mapping);
            _view = null;
            _mapping = 0;
            _closed.SetResult();
        }
    }

    internal static bool IsEnabled()
    {
        const int localMachine = unchecked((int)0x80000002);
        const uint keyQueryValue = 1;
        const uint regDword = 4;
        if (RegOpenKeyExW(localMachine, @"Software\Microsoft\Avalon.Graphics", 0, keyQueryValue, out nint key) != 0)
            return false;

        try
        {
            uint value = 0;
            uint size = sizeof(uint);
            return RegQueryValueExW(key, "EnableDebugControl", 0, out uint type, &value, ref size) == 0
                && type == regDword && value != 0;
        }
        finally { RegCloseKey(key); }
    }

    private static int HResultFromWin32(int error) => error <= 0 ? error : unchecked((int)0x80070000) | (error & 0xffff);

    [LibraryImport("advapi32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int RegOpenKeyExW(nint key, string subKey, uint options, uint access, out nint result);

    [LibraryImport("advapi32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int RegQueryValueExW(nint key, string valueName, nint reserved, out uint type, uint* value, ref uint size);

    [LibraryImport("advapi32.dll")]
    private static partial int RegCloseKey(nint key);

    [LibraryImport("kernel32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint CreateFileMappingW(nint file, nint attributes, uint protection, uint maximumSizeHigh, uint maximumSizeLow, string name);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial nint MapViewOfFile(nint mapping, uint access, uint offsetHigh, uint offsetLow, nuint bytesToMap);

    [LibraryImport("kernel32.dll")]
    private static partial int UnmapViewOfFile(nint view);

    [LibraryImport("kernel32.dll")]
    private static partial int CloseHandle(nint handle);
}
