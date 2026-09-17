using Game.Combat.HitDetection;
using Game.World.Core;

namespace Game.Combat.Damage;

public sealed record DamageRequest(
    string SourceId,
    string TargetId,
    float Amount,
    DamageType DamageType,
    WorldCoordinate HitPoint,
    WorldCoordinate Direction,
    bool Critical,
    string? WeaponId,
    string? AttackId,
    long Timestamp,
    HitZone HitZone = HitZone.Unknown,
    float Penetration = 0f);
