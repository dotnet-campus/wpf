using System.Diagnostics;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;

namespace WpfGfxShape.ComAcceptance;

internal static unsafe class EventProxyProcessExit
{
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void DisposeCallback(ref Descriptor descriptor);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int RaiseCallback(ref Descriptor descriptor, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] buffer, uint length);

    [StructLayout(LayoutKind.Sequential)]
    private struct Descriptor
    {
        internal nint Dispose;
        internal nint Raise;
        internal nint Handle;
    }

    private static readonly DisposeCallback DisposeDelegate = Dispose;
    private static readonly RaiseCallback RaiseDelegate = static (ref Descriptor descriptor, byte[] buffer, uint length) => 0;

    internal static int Run(string[] args)
    {
        if (args.Length != 3 || args[0] is not ("original" or "candidate")) return 64;

        string selected = Path.GetFullPath(args[1], AppContext.BaseDirectory);
        string receipt = Path.GetFullPath(args[2], AppContext.BaseDirectory);
        Directory.CreateDirectory(Path.GetDirectoryName(receipt)!);
        using (File.Open(receipt, FileMode.CreateNew)) { }

        string[] before = GraphicsModules();
        Record(receipt, "process-entry", new
        {
            Role = args[0], Selected = selected, Executable = Environment.ProcessPath,
            Architecture = RuntimeInformation.ProcessArchitecture.ToString(), Runtime = RuntimeInformation.FrameworkDescription,
            GraphicsModules = before
        });
        if (before.Length != 0 || !string.Equals(Path.GetFileName(selected), "wpfgfx_cor3.dll", StringComparison.OrdinalIgnoreCase)) return 1;

        // Hold the selected module for the lifetime of the process, including ProcessExit.
        nint module = NativeLibrary.Load(selected, typeof(EventProxyProcessExit).Assembly,
            DllImportSearchPath.UseDllDirectoryForDependencies | DllImportSearchPath.ApplicationDirectory | DllImportSearchPath.System32);
        string[] loaded = GraphicsModules();
        if (!IsOnlySelected(loaded, selected))
        {
            Record(receipt, "unexpected-graphics-modules", loaded);
            return 1;
        }

        string actual = loaded[0];
        using (var file = File.OpenRead(actual))
        using (var pe = new PEReader(file, PEStreamOptions.LeaveOpen))
        {
            Machine machine = pe.PEHeaders.CoffHeader.Machine;
            bool managed = pe.PEHeaders.CorHeader is not null;
            file.Position = 0;
            Record(receipt, "module-identity", new { Actual = actual, Machine = machine.ToString(), Managed = managed, Sha256 = Convert.ToHexString(SHA256.HashData(file)) });
            Machine expected = RuntimeInformation.ProcessArchitecture switch
            {
                Architecture.X86 => Machine.I386,
                Architecture.X64 => Machine.Amd64,
                Architecture.Arm64 => Machine.Arm64,
                _ => Machine.Unknown
            };
            if (managed || expected == Machine.Unknown || machine != expected) return 1;
        }

        var create = (delegate* unmanaged[Stdcall]<Descriptor*, nint*, int>)NativeLibrary.GetExport(module, "MILCreateEventProxy");
        var state = new CallbackState(receipt);
        var descriptor = new Descriptor
        {
            Dispose = Marshal.GetFunctionPointerForDelegate(DisposeDelegate),
            Raise = Marshal.GetFunctionPointerForDelegate(RaiseDelegate),
            Handle = GCHandle.ToIntPtr(GCHandle.Alloc(state))
        };
        nint proxy = 0;
        int hr = create(&descriptor, &proxy);
        Record(receipt, "create-return", new { HResult = hr, HasProxy = proxy != 0 });
        if (hr != 0 || proxy == 0) return 1;

        nint ownedProxy = proxy;
        AppDomain.CurrentDomain.ProcessExit += (_, _) => ReleaseOnExit(ownedProxy, selected, state);
        Record(receipt, "main-returning", new { IntendedExitCode = 0 });
        return 0;
    }

    private static void ReleaseOnExit(nint proxy, string selected, CallbackState state)
    {
        string[] before = GraphicsModules();
        Record(state.Receipt, "process-exit-enter", before);
        if (!IsOnlySelected(before, selected))
        {
            Environment.ExitCode = 1;
            return;
        }

        var release = (delegate* unmanaged[Stdcall]<nint, uint>)(*(void***)proxy)[2];
        int disposalsBeforeRelease = state.DisposeCalls;
        Record(state.Receipt, "release-enter", new { DisposeCalls = disposalsBeforeRelease });
        uint remaining = release(proxy);
        string[] after = GraphicsModules();
        bool passed = remaining == 0 && disposalsBeforeRelease == 0 && state.DisposeCalls == 1
            && state.DisposeCompleted && IsOnlySelected(after, selected);
        Record(state.Receipt, "release-return", new { Remaining = remaining, state.DisposeCalls, state.DisposeCompleted, GraphicsModules = after, Passed = passed });
        if (!passed) Environment.ExitCode = 1;
    }

    private static void Dispose(ref Descriptor descriptor)
    {
        GCHandle handle = GCHandle.FromIntPtr(descriptor.Handle);
        var state = (CallbackState)handle.Target!;
        state.DisposeCalls++;
        Record(state.Receipt, "dispose-enter", new { state.DisposeCalls });
        handle.Free();
        state.DisposeCompleted = true;
        Record(state.Receipt, "dispose-complete", new { state.DisposeCalls });
    }

    private static string[] GraphicsModules()
    {
        using var process = Process.GetCurrentProcess();
        return process.Modules.Cast<ProcessModule>()
            .Where(module => string.Equals(module.ModuleName, "wpfgfx_cor3.dll", StringComparison.OrdinalIgnoreCase)
                || string.Equals(module.ModuleName, "wpfgfx.dll", StringComparison.OrdinalIgnoreCase)
                || string.Equals(module.ModuleName, "wpfgfx_v0400.dll", StringComparison.OrdinalIgnoreCase)
                || string.Equals(module.ModuleName, "wpfgfx_v0300.dll", StringComparison.OrdinalIgnoreCase))
            .Select(module => module.FileName).ToArray();
    }

    private static bool IsOnlySelected(string[] modules, string selected)
        => modules.Length == 1 && string.Equals(modules[0], selected, StringComparison.OrdinalIgnoreCase);

    private static void Record(string receipt, string stage, object data)
    {
        using var stream = new FileStream(receipt, FileMode.Append, FileAccess.Write, FileShare.Read);
        using var writer = new StreamWriter(stream, leaveOpen: true);
        writer.WriteLine(JsonSerializer.Serialize(new { Stage = stage, Pid = Environment.ProcessId, Thread = Environment.CurrentManagedThreadId, Data = data }));
        writer.Flush();
        stream.Flush(true);
    }

    private sealed class CallbackState(string receipt)
    {
        internal string Receipt { get; } = receipt;
        internal int DisposeCalls;
        internal bool DisposeCompleted;
    }
}
