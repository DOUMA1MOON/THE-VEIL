namespace Game.Combat.Interfaces;

/// <summary>
/// Explicit ownership marker for Combat-created adapter bindings.
/// Combat may dispose the binding, but never the authoritative World/Character/NPC object behind it.
/// </summary>
public interface ICombatOwnedTargetBinding : ICombatTarget, System.IDisposable
{
}
