using Game.Combat.Interfaces;

namespace Game.Combat.Integration;

public sealed class AnimationIntegration
{
    private readonly ICombatAnimationProvider? _provider;
    public AnimationIntegration(ICombatAnimationProvider? provider = null) => _provider = provider;
    public void Play(string entityId, string? animationId) { if (!string.IsNullOrWhiteSpace(animationId)) _provider?.Play(entityId, animationId); }
}
