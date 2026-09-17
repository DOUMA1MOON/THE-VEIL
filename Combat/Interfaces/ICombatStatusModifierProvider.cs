namespace Game.Combat.Interfaces;

public interface ICombatStatusModifierProvider
{
    float GetDamageModifier(string sourceId, string targetId, Damage.DamageType damageType);
}
