using System.Buffers.Binary;

namespace WpfGfxShape.Core.Av;

internal sealed class MediaEventProxy : IDisposable
{
    private readonly object _lock = new();
    private EventProxy? _proxy;
    private StateThread? _thread;
    private int _lastDispatchResult;
    private int _callbacksInFlight;
    private int _itemsInFlight;
    private bool _disposeReleased;
    private bool _invalidated;

    internal void Invalidate()
    {
        lock (_lock) _invalidated = true;
    }
    private readonly TaskCompletionSource _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
    internal Task Completion => _completion.Task;
    internal int CallbacksInFlight { get { lock (_lock) return _callbacksInFlight; } }

    private MediaEventProxy(EventProxy proxy) => _proxy = proxy;
    internal int LastDispatchResult => Volatile.Read(ref _lastDispatchResult);
    internal uint ThreadId => _thread?.ThreadId ?? 0;

    internal static int Create(EventProxy proxy, out MediaEventProxy? value)
    {
        ArgumentNullException.ThrowIfNull(proxy);
        value = null;
        MediaEventProxy candidate;
        try { candidate = new MediaEventProxy(proxy); }
        catch (OutOfMemoryException) { return unchecked((int)0x8007000E); }
        if (proxy.AddRef() == 0) return unchecked((int)0x80070006);
        int result = StateThread.Acquire(out candidate._thread);
        if (result < 0) { proxy.Release(); return result; }
        value = candidate;
        return 0;
    }

    internal int RaiseEvent(uint eventType, int failureHr = 0) => Enqueue(eventType, null, null, failureHr);
    internal int RaiseEvent(uint eventType, string? type, string? param, int failureHr = 0)
        => Enqueue(eventType, type ?? string.Empty, param ?? string.Empty, failureHr);

    private int Enqueue(uint eventType, string? type, string? param, int failureHr)
    {
        EventProxy? proxy;
        lock (_lock) { proxy = _proxy; }
        if (proxy is null || proxy.AddRef() == 0) return unchecked((int)0x80070006);
        bool transferred = false;
        try
        {
            lock (_lock)
            {
                if (_invalidated || _proxy != proxy || _thread is null) return unchecked((int)0x80070006);
                EventItem item;
                try { item = new EventItem(this, proxy, eventType, type, param, failureHr); }
                catch (OutOfMemoryException) { return unchecked((int)0x8007000E); }
                int result = _thread.AddItem(item);
                transferred = result >= 0;
                if (transferred) _itemsInFlight++;
                return result;
            }
        }
        finally
        {
            // Callback code can dispose this owner; never acquire its callback lock under the owner lock.
            if (!transferred) proxy.Release();
        }
    }

    // Shutdown callers own this instance until the call returns; do not hold the owner lock while waiting.
    internal void Shutdown() => _proxy!.Shutdown();

    /// <summary>Releases this owner's references; queued items retain their own proxy reference.</summary>
    public void Dispose() => Dispose(waitForEventThread: true);

    internal void Dispose(bool waitForEventThread)
    {
        EventProxy? proxy;
        StateThread? thread;
        lock (_lock)
        {
            proxy = _proxy;
            if (proxy is null) return;
            thread = _thread;
            _proxy = null;
            _thread = null;
        }
        try { proxy.Release(); }
        finally
        {
            try { thread?.Release(waitForEventThread); }
            finally
            {
                lock (_lock)
                {
                    _disposeReleased = true;
                    if (_itemsInFlight == 0) _completion.TrySetResult();
                }
            }
        }
    }

    private sealed class EventItem(MediaEventProxy owner, EventProxy proxy, uint eventType, string? type, string? param, int failureHr) : IAvEventWorkItem
    {
        private readonly char[]? _type = CopyString(type);
        private readonly char[]? _param = CopyString(param);

        private static char[]? CopyString(string? value)
        {
            if (value is null) return null;
            ReadOnlySpan<char> source = value.AsSpan();
            int zero = source.IndexOf('\0');
            if (zero >= 0) source = source[..zero];
            char[] copy = new char[source.Length + 1];
            source.CopyTo(copy);
            return copy;
        }

        public void Run()
        {
            // Owner release does not cancel queued items; each item holds its own proxy reference.
            lock (owner._lock)
            {
                if (owner._invalidated) return;
                owner._callbacksInFlight++;
            }
            try
            {
                int result;
                if (_type is null)
                {
                    Span<byte> packet = stackalloc byte[20];
                    packet.Clear();
                    WriteHeader(packet, eventType, failureHr, 0, 0);
                    result = proxy.RaiseEvent(packet);
                }
                else
                {
                    result = BuildPacket(eventType, failureHr, _type.AsSpan()[..^1], _param.AsSpan()[..^1], out byte[]? packet);
                    if (result >= 0) result = proxy.RaiseEvent(packet);
                }
                Volatile.Write(ref owner._lastDispatchResult, result);
            }
            finally
            {
                lock (owner._lock)
                {
                    owner._callbacksInFlight--;

                }
            }
        }
        public void Dispose()
        {
            try { proxy.Release(); }
            finally
            {
                lock (owner._lock)
                {
                    owner._itemsInFlight--;
                    if (owner._disposeReleased && owner._itemsInFlight == 0) owner._completion.TrySetResult();
                }
            }
        }
    }

    private static void WriteHeader(Span<byte> packet, uint eventType, int failureHr, int typeLength, int paramLength)
    {
        BinaryPrimitives.WriteUInt32LittleEndian(packet, eventType);
        BinaryPrimitives.WriteInt32LittleEndian(packet[4..], failureHr);
        BinaryPrimitives.WriteUInt32LittleEndian(packet[8..], (uint)typeLength);
        BinaryPrimitives.WriteUInt32LittleEndian(packet[12..], (uint)paramLength);
    }

    private static int BuildPacket(uint eventType, int failureHr, ReadOnlySpan<char> first, ReadOnlySpan<char> second, out byte[]? packet)
    {
        packet = null;
        long size = 20L + 2L * (first.Length + (long)second.Length);
        if (size > 4096) return unchecked((int)0x80070057);
        try { packet = new byte[(int)size]; }
        catch (OutOfMemoryException) { return unchecked((int)0x8007000E); }
        WriteHeader(packet, eventType, failureHr, first.Length, second.Length);
        int offset = 16;
        // Preserve UTF-16 code units (including unpaired surrogates), not encoding replacement fallbacks.
        foreach (char character in first) { BinaryPrimitives.WriteUInt16LittleEndian(packet.AsSpan(offset), character); offset += 2; }
        foreach (char character in second) { BinaryPrimitives.WriteUInt16LittleEndian(packet.AsSpan(offset), character); offset += 2; }
        return 0;
    }
}
