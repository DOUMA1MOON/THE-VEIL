using Game.Combat.Interfaces;

namespace Game.Combat.Integration;

public interface ICombatStoryRules : ICombatLethalDamagePolicy
{
    bool IsInvulnerable(string entityId);
    bool IsKillAllowed(string entityId);
    bool IsCombatAllowed(string entityId);
    void OnCombatOutcome(string sourceId, string? targetId, bool victory);

    bool ICombatLethalDamagePolicy.AllowLethalDamage(string sourceId, string targetId) => IsKillAllowed(targetId);
}

public sealed class StoryIntegration
{
    public ICombatStoryRules? Rules { get; }
    public StoryIntegration(ICombatStoryRules? rules = null) => Rules = rules;
}
