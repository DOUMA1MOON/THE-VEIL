namespace Game.Combat.Interfaces;

/// <summary>Optional transaction rollback used when a shot was reserved but Combat could not start.</summary>
public interface ICombatAmmoRefundProvider
{
    bool TryRefundAmmo(string entityId, string weaponId, int amount);
}
