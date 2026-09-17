namespace Game.Combat.Data;

public sealed class CombatRules
{
    public bool AllowFriendlyFire { get; init; }
    public bool AllowDeadTargets { get; init; }
    public bool AllowCombatInRestrictedAreas { get; init; }
    public float MaxTargetDistance { get; init; } = 250f;
    public float DefaultCriticalMultiplier { get; init; } = 1.5f;
    public float MinimumDamage { get; init; }
    public float DefaultHeadMultiplier { get; init; } = 2f;
    public float DefaultTorsoMultiplier { get; init; } = 1f;
    public float DefaultArmMultiplier { get; init; } = .7f;
    public float DefaultLegMultiplier { get; init; } = .6f;
    public float DefaultMeleeRadius { get; init; } = .35f;
    public float DefaultProjectileSpeed { get; init; } = 100f;
}
