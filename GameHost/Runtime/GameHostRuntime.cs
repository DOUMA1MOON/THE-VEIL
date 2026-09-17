namespace GameHost.Runtime;

using GameHost.Adapters;

public sealed class GameHostRuntime
{
    private readonly IReadOnlyList<ISystemAdapter> _adapters;
    private int _state;
    public GameHostServices Services { get; }

    public GameHostRuntime(IEnumerable<ISystemAdapter> adapters)
    {
        _adapters = adapters?.ToArray() ?? throw new ArgumentNullException(nameof(adapters));
        Services = new GameHostServices();
    }

    public bool IsStarted => Volatile.Read(ref _state) == 1;
    public IReadOnlyList<string> AdapterNames => _adapters.Select(a => a.Name).ToArray();

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (Interlocked.CompareExchange(ref _state, 2, 0) != 0)
            return;

        var initialized = new List<ISystemAdapter>(_adapters.Count);
        try
        {
            ValidateAdapters();
            foreach (var adapter in _adapters)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await adapter.InitializeAsync(cancellationToken).ConfigureAwait(false);
                initialized.Add(adapter);
            }
            Volatile.Write(ref _state, 1);
        }
        catch
        {
            for (var i = initialized.Count - 1; i >= 0; i--)
            {
                try { await initialized[i].ShutdownAsync(CancellationToken.None).ConfigureAwait(false); }
                catch { }
            }
            Volatile.Write(ref _state, 0);
            throw;
        }
    }

    private void ValidateAdapters()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var adapter in _adapters)
        {
            ArgumentNullException.ThrowIfNull(adapter);
            if (string.IsNullOrWhiteSpace(adapter.Name))
                throw new InvalidOperationException("A GameHost adapter has no name.");
            if (!seen.Add(adapter.Name))
                throw new InvalidOperationException($"Duplicate GameHost adapter: {adapter.Name}");
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (Interlocked.Exchange(ref _state, 0) != 1)
            return;

        for (var i = _adapters.Count - 1; i >= 0; i--)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await _adapters[i].ShutdownAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
