namespace Game.Combat.Interfaces;

public interface ICombatCriticalHitResolver
{
    bool Resolve(string attackerId, string attackId, long timestamp, float chance);
}
