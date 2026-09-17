namespace Game.Combat.Events;

public enum CombatEventType
{
    EnemyDetected, AttackStarted, AttackHit, AttackMissed, AttackRejected, DamageReceived, CriticalHit,
    Blocked, Dodged, Parried, KnockedDown, CombatStarted, CombatEnded, Death,
    EnemyDefeated, NPCDefeated, DamageDealt, WeaponUsed, CombatCompleted,
    ReloadStarted, ReloadCompleted, ReloadCancelled, CombatAborted
}
