using System.Runtime.InteropServices;

namespace WpfGfxShape.Core;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal readonly struct MilMediaPlayerCommand
{
    internal readonly MilCommand Type;
    internal readonly uint Handle;
    internal readonly ulong Media;
    internal readonly int NotifyUceDirect;

    internal MilMediaPlayerCommand(uint handle, ulong media, int notifyUceDirect)
    {
        Type = MilCommand.MediaPlayer;
        Handle = handle;
        Media = media;
        NotifyUceDirect = notifyUceDirect;
    }
}

internal static partial class GeneratedProtocolPacketWriter
{
    // Serialization does not AddRef; the caller supplies one transport-owned reference.
    internal static byte[] WriteMediaPlayer(uint handle, ulong media, int notifyUceDirect)
        => WriteDrawing(new MilMediaPlayerCommand(handle, media, notifyUceDirect));
}

internal sealed unsafe partial class GeneratedMediaPlayerResource : GeneratedProtocolResource
{
    internal GeneratedMediaPlayerResource() : base(MilResourceType.MediaPlayer) { }

    private static readonly object SurfaceResourcesGate = new();
    private static readonly Dictionary<nint, GeneratedMediaPlayerResource> SurfaceResources = new();
    // Channel handles are local to a channel; the provider ABI has no channel argument.
    private static nint _nextSurfaceResourceToken;

    private nint _surfaceResourceToken;
    private nint _systemMedia;
    private nint _externalProvider;
    private readonly object _systemGate = new();
    private Av.SystemMediaSource? _systemSource;
    private Av.IndependentVideoFrameOwner? _independentFrames;
    private Av.IndependentVideoPlaybackOwner? _independentPlayer;

    internal void BindIndependentPlayer(Av.IndependentVideoPlaybackOwner player)
    {
        ArgumentNullException.ThrowIfNull(player);
        lock (_systemGate)
        {
            ObjectDisposedException.ThrowIf(IsReleased, this);
            if (_independentPlayer is not null) _independentPlayer.FrameReady -= OnIndependentFrame;
            _independentPlayer = player;
            _independentFrames = player.Frames;
            player.FrameReady += OnIndependentFrame;
        }
        NotifyFrameReady();
    }

    private void OnIndependentFrame(long timestamp)
    {
        lock (_systemGate)
        {
            if (IsReleased || _independentPlayer is null) return;
            NotifyFrameReady();
        }
    }

    internal void BindIndependentFrames(Av.IndependentVideoFrameOwner frames)
    {
        ArgumentNullException.ThrowIfNull(frames);
        lock (_systemGate)
        {
            ObjectDisposedException.ThrowIf(IsReleased, this);
            _independentFrames = frames;
        }
        NotifyFrameReady();
    }
    private int _systemFramePending;
    private bool _systemCompositionRegistered;

    private Action? _systemListener;

    internal nint SurfaceResourceToken => _surfaceResourceToken;

    internal static GeneratedMediaPlayerResource? ResolveSurfaceResource(nint token)
    {
        lock (SurfaceResourcesGate) return SurfaceResources.GetValueOrDefault(token);
    }

    private void PublishSurfaceResource()
    {
        if (_surfaceResourceToken != 0) return;
        lock (SurfaceResourcesGate)
        {
            nint token = ++_nextSurfaceResourceToken;
            SurfaceResources.Add(token, this);
            _surfaceResourceToken = token;
        }
    }

    internal int RegisterSurfaceResource(Av.SystemMediaSource source)
    {
        lock (_systemGate)
        {
            if (IsReleased || !ReferenceEquals(_systemSource, source)) return Direct3D9Factory.InvalidArgumentHResult;
            try { SubscribeSurfaceResource(source); }
            catch (OutOfMemoryException) { return unchecked((int)0x8007000E); }
            return 0;
        }
    }

    private void SubscribeSurfaceResource(Av.SystemMediaSource source)
    {
        if (_systemListener is not null) return;
        Action? listener = null;
        listener = () => OnSystemEvent(listener!);
        source.Subscribe(listener, (changed, invalidateResources) => OnSystemComposition(listener, changed, invalidateResources));
        _systemListener = listener;
    }

    internal int UnregisterSurfaceResource(Av.SystemMediaSource source)
    {
        lock (_systemGate)
        {
            if (!ReferenceEquals(_systemSource, source)) return Direct3D9Factory.InvalidArgumentHResult;
            UnsubscribeSurfaceResource();
            return 0;
        }
    }

    private void UnsubscribeSurfaceResource()
    {
        if (_systemListener is not null) _systemSource?.Unsubscribe(_systemListener);
        _systemListener = null;
    }

    private void OnSystemEvent(Action listener)
    {
        lock (_systemGate)
        {
            if (_systemListener != listener || _systemMedia == 0 || IsReleased) return;
            Interlocked.Exchange(ref _systemFramePending, 1);
            _composition?.ScheduleCompositionPass();
        }
        NotifyFrameReady();
    }

    private bool OnSystemComposition(Action listener, bool changed, bool invalidateResources)
    {
        bool direct;
        lock (_systemGate)
        {
            if (_systemListener != listener || _systemMedia == 0 || IsReleased) return false;
            if (changed) Interlocked.Exchange(ref _systemFramePending, 1);
            if (invalidateResources) ((Av.ICompositionVideoNotification)this).InvalidateLastCompositionSampleTime();
            direct = ((Av.ICompositionVideoNotification)this).NewFrame();
        }
        if (invalidateResources) NotifyFrameReady();
        return !direct;
    }

    internal int AcquireSystemFrame(out Av.SystemVideoSample? sample)
    {
        sample = null;
        nint media;
        lock (_systemGate)
        {
            if (IsReleased) return 0;
            if (_systemSource is not null) return _systemSource.Acquire(out sample);
            if (_independentFrames is not null) return _independentFrames.Acquire(out sample);
            media = _systemMedia;
            if (media == 0) return 0;
            Direct3D9Factory.AddRef(media);
        }
        Interlocked.Exchange(ref _systemFramePending, 0);
        try
        {
            int result = Av.SystemVideoSample.Acquire(media, false, true, out sample, out bool newFrame);
            if (result >= 0 && newFrame) NotifyFrameReady();
            return result;
        }
        finally
        {
            Direct3D9Factory.Release(media);
        }
    }

    private void ReleaseSystemMedia()
    {
        nint media, provider;
        lock (_systemGate)
        {
            UnsubscribeSurfaceResource();
            if (_surfaceResourceToken != 0)
            {
                lock (SurfaceResourcesGate) SurfaceResources.Remove(_surfaceResourceToken);
                _surfaceResourceToken = 0;
            }
            _systemSource = null;
            if (_independentPlayer is not null) _independentPlayer.FrameReady -= OnIndependentFrame;
            _independentPlayer = null;
            _independentFrames = null;
            media = _systemMedia;
            _systemMedia = 0;
            provider = _externalProvider;
            _externalProvider = 0;
        }
        if (_systemCompositionRegistered)
        {
            _composition?.UnregisterVideo(this);
            _systemCompositionRegistered = false;
        }
        Direct3D9Factory.Release(provider);
        Direct3D9Factory.Release(media);
    }

    private bool _notifyUceDirect;
    internal bool NotifyUceDirect
    {
        get => Volatile.Read(ref _notifyUceDirect);
        private set => Volatile.Write(ref _notifyUceDirect, value);
    }

    internal int ProcessCommand(ReadOnlySpan<byte> packet)
    {
        if (IsReleased || packet.Length != Marshal.SizeOf<MilMediaPlayerCommand>())
        {
            return Direct3D9Factory.UceMalformedPacketHResult;
        }

        MilMediaPlayerCommand value = MemoryMarshal.Read<MilMediaPlayerCommand>(packet);
        if (value.Type != MilCommand.MediaPlayer || (IntPtr.Size == 4 && value.Media > uint.MaxValue))
        {
            return Direct3D9Factory.UceMalformedPacketHResult;
        }

        NotifyUceDirect = value.NotifyUceDirect != 0;
        nint media = unchecked((nint)value.Media);
        nint provider = 0;
        try
        {
            if (media == 0)
            {
                return unchecked((int)0x80070006); // Native IFCNULL returns E_HANDLE.
            }

            Av.SystemMediaSource? source = Av.SystemMediaSource.Resolve(media);
            if (source is null)
            {
                // Accept caller-owned providers without loading or creating an external backend.
                Guid providerId = new("E6F1CC74-A0EB-4EBE-8241-089D1CB079D7");
                int query = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(void***)media)[0])(media, &providerId, &provider);
                if (query < 0) return query;
                if (provider == 0) return Direct3D9Factory.NoInterfaceHResult;
            }
            lock (_systemGate)
            {
                if (_systemMedia != 0)
                    return ReferenceEquals(_systemSource, source) && _externalProvider == provider
                        ? 0 : Direct3D9Factory.InvalidArgumentHResult;

                bool registeredComposition = false;
                if (!_systemCompositionRegistered && _composition is not null)
                {
                    int registration = _composition.RegisterVideo(this);
                    if (registration < 0) return registration;
                    _systemCompositionRegistered = registeredComposition = true;
                }
                if (source is not null)
                {
                    try
                    {
                        PublishSurfaceResource();
                        SubscribeSurfaceResource(source);
                    }
                    catch (OutOfMemoryException)
                    {
                        if (registeredComposition)
                        {
                            _composition?.UnregisterVideo(this);
                            _systemCompositionRegistered = false;
                        }
                        return unchecked((int)0x8007000E);
                    }
                }
                if (_independentPlayer is not null) _independentPlayer.FrameReady -= OnIndependentFrame;
                _independentPlayer = null;
                _independentFrames = null;
                _systemSource = source;
                _systemMedia = media;
                _externalProvider = provider;
                media = 0;
                provider = 0;
            }
            NotifyChanged();
            return 0;
        }
        finally
        {
            Direct3D9Factory.Release(media);
            Direct3D9Factory.Release(provider);
        }
    }
}
