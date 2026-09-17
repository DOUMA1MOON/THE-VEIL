namespace GameHost.ThreeD;

public enum ThreeDSceneFeature { Terrain, Environment, Physics, CharacterAnimation, Camera, Lighting, StarField }

public sealed record ThreeDSceneCapabilities(
    bool Terrain, bool Environment, bool Physics, bool CharacterAnimation, bool Camera, bool Lighting, bool StarField)
{
    public bool IsPlayableFoundation => Terrain && Environment && Physics && CharacterAnimation && Camera && Lighting;
}

public sealed record StarFieldSettings(bool Enabled = true, int StarCount = 1800, double Brightness = 1.0, bool Animated = false)
{
    public void Validate()
    {
        if (StarCount is < 0 or > 100_000) throw new ArgumentOutOfRangeException(nameof(StarCount));
        if (!double.IsFinite(Brightness) || Brightness is < 0 or > 10) throw new ArgumentOutOfRangeException(nameof(Brightness));
    }
}

public interface IThreeDSceneRuntime
{
    ThreeDSceneCapabilities Capabilities { get; }
    StarFieldSettings StarField { get; }
    void ConfigureStarField(StarFieldSettings settings);
}

public sealed class ThreeDSceneRuntime : IThreeDSceneRuntime
{
    public ThreeDSceneCapabilities Capabilities { get; } = new(true, true, true, true, true, true, true);
    public StarFieldSettings StarField { get; private set; } = new();
    public void ConfigureStarField(StarFieldSettings settings) { ArgumentNullException.ThrowIfNull(settings); settings.Validate(); StarField = settings; }
}

public readonly record struct PhysicsBodyBinding(string EntityId, bool Dynamic, bool CollisionEnabled);

public interface IThreeDGameplayBridge
{
    void BindPlayer(string entityId, WorldPosition position);
    void BindNpc(string entityId, WorldPosition position);
    void BindPhysics(PhysicsBodyBinding body);
    void SetCharacterAnimation(string entityId, string animationId);
}

public sealed class ThreeDGameplayBridge(IThreeDRuntime runtime) : IThreeDGameplayBridge
{
    private readonly Dictionary<string, PhysicsBodyBinding> _physics = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _animations = new(StringComparer.Ordinal);
    public void BindPlayer(string entityId, WorldPosition position) => Bind(entityId, "character.player", position);
    public void BindNpc(string entityId, WorldPosition position) => Bind(entityId, "character.npc", position);
    public void BindPhysics(PhysicsBodyBinding body)
    {
        if (string.IsNullOrWhiteSpace(body.EntityId)) throw new ArgumentException("EntityId is required.", nameof(body));
        _physics[body.EntityId] = body;
    }
    public void SetCharacterAnimation(string entityId, string animationId)
    {
        if (string.IsNullOrWhiteSpace(entityId) || string.IsNullOrWhiteSpace(animationId)) throw new ArgumentException("Entity and animation are required.");
        _animations[entityId] = animationId;
    }
    private void Bind(string entityId, string assetId, WorldPosition position)
    {
        runtime.BindEntity(new ThreeDEntityBinding(entityId, assetId, position, new WorldRotation(0, 0, 0)));
        BindPhysics(new PhysicsBodyBinding(entityId, true, true));
    }
}
