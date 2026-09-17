using Game.Combat.Core;

namespace Game.Combat.Targeting;

public sealed record TargetData(string EntityId, float Distance, bool Visible, bool Friendly, bool Hostile, float Threat, bool Alive = true, CombatState CombatState = CombatState.Idle);
