namespace Game.Combat.Interfaces;

public interface ICombatLethalDamagePolicy
{
    bool AllowLethalDamage(string sourceId, string targetId);
}
