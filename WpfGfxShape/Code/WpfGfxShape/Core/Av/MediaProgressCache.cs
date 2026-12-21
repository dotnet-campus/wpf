namespace WpfGfxShape.Core.Av;

internal sealed class MediaProgressCache
{
    private readonly object _gate = new();
    private readonly Channel _download = new(), _buffering = new();
    private long _position;
    private long _generation;
    internal long Generation { get { lock (_gate) return _generation; } }

    internal void InvalidatePendingRefreshes()
    {
        lock (_gate) _generation++;
    }

    private sealed class Channel
    {
        internal double Value;
        internal double? TimeoutOverride = 0;
    }

    internal void OverrideWithZero()
    {
        lock (_gate)
        {
            _generation++;
            _download.TimeoutOverride = _buffering.TimeoutOverride = 0;
        }
    }

    // Each queued request owns its completion ticket; a different request cannot wake its waiter.
    internal void Refresh(TaskCompletionSource ticket, Func<bool, (int Hr, double Value)> read,
        Func<long> readPosition, Action<int> failed, long generation = 0)
    {
        foreach (bool download in new[] { true, false })
        {
            var result = read(download);
            if (result.Hr < 0)
            {
                failed(result.Hr);
                return;
            }
            lock (_gate)
            {
                if (_generation != generation) return;
                Channel channel = download ? _download : _buffering;
                channel.Value = result.Value;
                channel.TimeoutOverride = null;
            }
        }
        long position = readPosition();
        lock (_gate)
        {
            if (_generation != generation) return;
            _position = position;
        }
        ticket.TrySetResult();
    }

    internal (double Download, double Buffering, long Position) Read(Task ticket, int milliseconds = 10)
    {
        bool completed = WaitForRefresh(ticket, milliseconds);
        lock (_gate)
        {
            return (ReadChannel(_download, completed), ReadChannel(_buffering, completed), _position);
        }
    }

    internal static bool WaitForRefresh(Task ticket, int milliseconds = 10)
        => Task.WaitAny([ticket], milliseconds) == 0 && ticket.IsCompletedSuccessfully;

    internal double ReadProgress(bool download, long generation, bool completed)
    {
        lock (_gate)
        {
            return ReadChannel(download ? _download : _buffering, completed && _generation == generation);
        }
    }

    private static double ReadChannel(Channel channel, bool completed)
    {
        return completed ? channel.Value : channel.TimeoutOverride ?? channel.Value;
    }
}
