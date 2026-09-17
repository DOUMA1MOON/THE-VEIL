namespace GameHost.ThreeD;

public readonly record struct WorldPosition(double X, double Y, double Z)
{
    public bool IsFinite => double.IsFinite(X) && double.IsFinite(Y) && double.IsFinite(Z);
}

public readonly record struct WorldRotation(double Pitch, double Yaw, double Roll)
{
    public bool IsFinite => double.IsFinite(Pitch) && double.IsFinite(Yaw) && double.IsFinite(Roll);
}

public readonly record struct CameraState(WorldPosition Position, WorldRotation Rotation, double FieldOfView)
{
    public bool IsValid => Position.IsFinite && Rotation.IsFinite && double.IsFinite(FieldOfView) && FieldOfView is >= 1 and <= 179;
}

public sealed record ThreeDEntityBinding(string EntityId, string AssetId, WorldPosition Position, WorldRotation Rotation)
{
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(EntityId)) throw new ArgumentException("EntityId is required.", nameof(EntityId));
        if (string.IsNullOrWhiteSpace(AssetId)) throw new ArgumentException("AssetId is required.", nameof(AssetId));
        if (!Position.IsFinite) throw new ArgumentException("Position must contain finite values.", nameof(Position));
        if (!Rotation.IsFinite) throw new ArgumentException("Rotation must contain finite values.", nameof(Rotation));
    }
}

public interface IThreeDRuntime
{
    bool IsInitialized { get; }
    CameraState Camera { get; }
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task ShutdownAsync(CancellationToken cancellationToken = default);
    void SetCamera(CameraState camera);
    void BindEntity(ThreeDEntityBinding binding);
    bool RemoveEntity(string entityId);
    IReadOnlyCollection<ThreeDEntityBinding> GetEntities();
}
