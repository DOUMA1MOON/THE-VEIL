namespace GameHost.Adapters;

public interface ISystemAdapter
{
    string Name { get; }
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task ShutdownAsync(CancellationToken cancellationToken = default);
}
