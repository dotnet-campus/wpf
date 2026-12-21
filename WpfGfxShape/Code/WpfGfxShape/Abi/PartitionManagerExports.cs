using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WpfGfxShape.Core;

namespace WpfGfxShape.Abi;

internal static class PartitionManagerExports
{
    internal static readonly object CompositionGate = new();
    private static object Gate => CompositionGate;

    internal static unsafe int GetComposedEventId(uint* output)
    {
        if (output == null) return unchecked((int)0x80070057);
        // The default native partition thread returns S_OK without writing an ID.
        lock (Gate) return _scheduler is null ? unchecked((int)0x88982F0C) : 0;
    }
    private static volatile PartitionScheduler? _scheduler;
    private static int _references;
    private static int _initializations;
    private static bool _explicitlyInitialized;
    private static Task? _retiringControl;

    [ThreadStatic] private static bool _inSynchronousRender;
    [ThreadStatic] private static PartitionScheduler? _synchronousScheduler;

    internal static bool IsPrimitiveSoftwareFallbackDisabled =>
        (_inSynchronousRender ? _synchronousScheduler : PartitionScheduler.Current ?? _scheduler)
            ?.DebugControl?.IsPrimitiveSoftwareFallbackDisabled == true;

    internal static int RenderSynchronously(GeneratedTargetRegistry targets)
    {
        bool previousScope = _inSynchronousRender;
        PartitionScheduler? previousScheduler = _synchronousScheduler;
        _synchronousScheduler = _scheduler;
        _inSynchronousRender = true;
        try { return targets.Render(signalPresent: false); }
        finally
        {
            _inSynchronousRender = previousScope;
            _synchronousScheduler = previousScheduler;
        }
    }

    internal static int Acquire(out PartitionScheduler? scheduler)
    {
        lock (Gate)
        {
            scheduler = null;
            if (_scheduler is null)
            {
                var candidate = new PartitionScheduler();
                if (candidate.InitializationResult < 0) return candidate.InitializationResult;
                _scheduler = candidate;
            }
            _references++;
            scheduler = _scheduler;
            return 0;
        }
    }

    internal static void Release()
    {
        PartitionScheduler? stop;
        lock (Gate) stop = ReleaseReference();
        Stop(stop);
    }

    private static PartitionScheduler? ReleaseReference()
    {
        if (_references == 0 || --_references != 0) return null;
        PartitionScheduler? stop = _scheduler;
        if (stop?.DebugControl is { } control) _retiringControl = control.Closed;
        _scheduler = null;
        _explicitlyInitialized = false;
        return stop;
    }

    // Native callers and render callbacks may still hold locks needed by a draining worker.
    private static bool CanWaitForWorker => !Monitor.IsEntered(Gate) && !UceChannelExports.HoldsChannelLock
        && !_inSynchronousRender && PartitionScheduler.Current is null;

    private static void Stop(PartitionScheduler? scheduler) => scheduler?.Stop(waitForExit: CanWaitForWorker);

    [UnmanagedCallersOnly(EntryPoint = "MilCompositionEngine_InitializePartitionManager", CallConvs = [typeof(CallConvStdcall)])]
    private static int Initialize(int priority)
    {
        if (priority is not (-2 or -1 or 0 or 1 or 2 or 15 or -15)) return unchecked((int)0x80070057);
        PartitionScheduler? stop = null;
        bool canWait = CanWaitForWorker;
        try
        {
            while (true)
            {
                Task retirement;
                lock (Gate)
                {
                    bool createControl = !_explicitlyInitialized && PartitionDebugControl.IsEnabled();
                    if (!createControl || !canWait || _retiringControl is not { IsCompleted: false } pending)
                        return InitializeCurrentGeneration(priority, createControl, out stop);

                    retirement = pending;
                }
                // Ordinary UCE acquisition may advance the generation while the old view drains.
                retirement.GetAwaiter().GetResult();
            }
        }
        catch (OutOfMemoryException error) { return PartitionScheduler.RecordFailure(error); }
        catch (InvalidOperationException error) { return PartitionScheduler.RecordFailure(error); }
        catch (System.ComponentModel.Win32Exception error) { return PartitionScheduler.RecordFailure(error); }
        catch (ExternalException error) { return PartitionScheduler.RecordFailure(error); }
        finally { Stop(stop); }
    }

    private static int InitializeCurrentGeneration(int priority, bool createControl, out PartitionScheduler? stop)
    {
        stop = null;
        PartitionDebugControl? control = null;
        bool acquired = false;
        bool initialized = false;
        try
        {
            if (createControl)
            {
                int create = PartitionDebugControl.TryCreate(out control);
                if (create < 0) return create;
            }

            int result = Acquire(out PartitionScheduler? scheduler);
            if (result < 0) return result;
            acquired = true;
            result = scheduler!.UpdatePriority(priority);
            if (result < 0) return result;
            if (!_explicitlyInitialized)
            {
                scheduler.DebugControl = control;
                control = null;
                _explicitlyInitialized = true;
            }
            _initializations++;
            initialized = true;
            return 0;
        }
        finally
        {
            control?.Close();
            if (acquired && !initialized) stop = ReleaseReference();
        }
    }

    [UnmanagedCallersOnly(EntryPoint = "MilCompositionEngine_UpdateSchedulerSettings", CallConvs = [typeof(CallConvStdcall)])]
    private static int Update(int priority)
    {
        lock (Gate) return _scheduler?.UpdatePriority(priority) ?? unchecked((int)0x8000FFFF);
    }

    [UnmanagedCallersOnly(EntryPoint = "MilCompositionEngine_DeinitializePartitionManager", CallConvs = [typeof(CallConvStdcall)])]
    private static int Deinitialize()
    {
        PartitionScheduler? stop;
        lock (Gate)
        {
            if (_initializations == 0) return 0;
            _initializations--;
            stop = ReleaseReference();
        }
        Stop(stop);
        return 0;
    }
}
