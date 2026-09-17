namespace GameHost.ThreeD;

public sealed class ThreeDRuntime : IThreeDRuntime
{
    private readonly Dictionary<string, ThreeDEntityBinding> _entities = new(StringComparer.Ordinal);
    private readonly object _gate = new();
    private int _initialized;
    private CameraState _camera = new(new WorldPosition(0, 1.7, 0), new WorldRotation(0, 0, 0), 60);

    public bool IsInitialized => Volatile.Read(ref _initialized) == 1;
    public CameraState Camera => _camera;

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (Interlocked.Exchange(ref _initialized, 1) == 1) return Task.CompletedTask;
        return Task.CompletedTask;
    }

    public Task ShutdownAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate) _entities.Clear();
        Interlocked.Exchange(ref _initialized, 0);
        return Task.CompletedTask;
    }

    public void SetCamera(CameraState camera)
    {
        if (!camera.IsValid) throw new ArgumentOutOfRangeException(nameof(camera), "Invalid camera state.");
        EnsureInitialized();
        _camera = camera;
    }

    public void BindEntity(ThreeDEntityBinding binding)
    {
        ArgumentNullException.ThrowIfNull(binding);
        binding.Validate();
        EnsureInitialized();
        lock (_gate) _entities[binding.EntityId] = binding;
    }

    public bool RemoveEntity(string entityId)
    {
        if (string.IsNullOrWhiteSpace(entityId)) return false;
        EnsureInitialized();
        lock (_gate) return _entities.Remove(entityId);
    }

    public IReadOnlyCollection<ThreeDEntityBinding> GetEntities()
    {
        EnsureInitialized();
        lock (_gate) return _entities.Values.ToArray();
    }

    private void EnsureInitialized()
    {
        if (!IsInitialized) throw new InvalidOperationException("3D runtime is not initialized.");
    }
}
