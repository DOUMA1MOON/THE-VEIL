namespace GameHost.Adapters;

public abstract class SystemAdapterBase : ISystemAdapter
{
    private int _initialized;

    public abstract string Name { get; }
    public bool IsInitialized => Volatile.Read(ref _initialized) == 1;

    public virtual Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (Interlocked.Exchange(ref _initialized, 1) == 1)
            return Task.CompletedTask;
        return Task.CompletedTask;
    }

    public virtual Task ShutdownAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Interlocked.Exchange(ref _initialized, 0);
        return Task.CompletedTask;
    }
}
