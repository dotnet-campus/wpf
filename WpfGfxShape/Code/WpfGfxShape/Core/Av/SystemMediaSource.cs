namespace WpfGfxShape.Core.Av;

// Independent backend adapter. No original-wpfgfx module or provider is created here.
internal sealed class SystemMediaSource
{
    private readonly IndependentMediaIdentity _identity;
    private readonly object _gate = new();
    private readonly Dictionary<Action, Func<bool, bool, bool>?> _listeners = new();

    internal SystemMediaSource(IndependentMediaIdentity identity) => _identity = identity;

    internal static unsafe int Create(nint client, byte canOpen, out nint output, bool requireVideoOnly = false)
    {
        nint value = 0;
        int result = Create(client, canOpen, &value, requireVideoOnly);
        output = value;
        return result;
    }

    internal static unsafe int Create(nint client, byte canOpen, nint* output, bool requireVideoOnly)
    {
        if (client == 0 || canOpen > 1) return unchecked((int)0x80070057);
        int result = EventProxy.CreateCom(client, out EventProxy? proxy, out bool acquired);
        // The original factory leaves the caller's slot alone until proxy QI succeeds.
        if (acquired) *output = 0;
        if (result < 0 || proxy is null) return result;
        try
        {
            IndependentMediaIdentity identity = IndependentMediaIdentity.Create();
            try
            {
                identity.RequireVideoOnly = requireVideoOnly;
                result = identity.AttachEvents(proxy);
                if (result < 0) return result;
                *output = identity.Pointer;
                return 0;
            }
            finally
            {
                if (*output == 0) Direct3D9Factory.Release(identity.Pointer);
            }
        }
        finally { proxy.Release(); }
    }

    // Lookup only: an unknown opaque address must never be dereferenced here.
    internal static SystemMediaSource? Resolve(nint media)
        => IndependentMediaIdentity.Resolve(media) is { } identity && identity.Pointer == media ? identity.Source : null;

    internal int Acquire(out SystemVideoSample? sample) => _identity.AcquireFrame(out sample);

    internal bool TryBeginCloseComposition(out bool ready) => _identity.TryBeginCloseComposition(out ready);

    internal void Subscribe(Action listener, Func<bool, bool, bool>? requestComposition = null)
    {
        ArgumentNullException.ThrowIfNull(listener);
        lock (_gate) _listeners.TryAdd(listener, requestComposition);
    }

    internal void Unsubscribe(Action listener)
    {
        ArgumentNullException.ThrowIfNull(listener);
        lock (_gate) _listeners.Remove(listener);
    }

    internal void NotifyFrame()
    {
        Action[] snapshot;
        lock (_gate) snapshot = _listeners.Keys.ToArray();
        foreach (Action listener in snapshot)
        {
            // Removal prevents new admission; a callback already admitted may finish.
            lock (_gate) { if (!_listeners.ContainsKey(listener)) continue; }
            listener();
        }
    }

    internal bool RequestComposition(bool changed, bool invalidateResources = false)
    {
        Action[] snapshot;
        lock (_gate) snapshot = _listeners.Keys.ToArray();
        bool needsUiFrame = false;
        foreach (Action listener in snapshot)
        {
            Func<bool, bool, bool>? request;
            lock (_gate) { if (!_listeners.TryGetValue(listener, out request)) continue; }
            if (request is not null) needsUiFrame |= request(changed, invalidateResources);
            else if (invalidateResources) listener();
        }
        return needsUiFrame;
    }
}
