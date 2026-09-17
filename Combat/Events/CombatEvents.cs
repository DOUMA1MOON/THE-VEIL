using Game.Combat.Core;

namespace Game.Combat.Events;

public sealed record CombatEvent(
    CombatEventType Type,
    string SourceId,
    string? TargetId = null,
    float Value = 0,
    string? AttackId = null,
    string? WeaponId = null,
    long Timestamp = 0,
    string? Reason = null,
    CombatOutcome? Outcome = null,
    string? ActorId = null,
    string? EncounterId = null);
