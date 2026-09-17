namespace Game.Combat.Interfaces;

public interface ICombatTargetLookup
{
    bool TryGetTarget(string entityId, out ICombatTarget target);
}
