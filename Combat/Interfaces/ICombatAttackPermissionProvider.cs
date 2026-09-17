namespace Game.Combat.Interfaces;

public interface ICombatAttackPermissionProvider
{
    bool CanAttack(string attackerId, string targetId);
}
