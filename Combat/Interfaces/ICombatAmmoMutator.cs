namespace Game.Combat.Interfaces;

public interface ICombatAmmoMutator
{
    bool TryConsumeAmmo(string entityId, string weaponId, int amount);
    /// <summary>Completes the Inventory-side reload transaction after Combat's reload timer expires.</summary>
    bool TryReload(string entityId, string weaponId);
}
