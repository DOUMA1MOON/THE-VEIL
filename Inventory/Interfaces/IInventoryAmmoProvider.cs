namespace Game.Inventory.Interfaces;
public interface IInventoryAmmoProvider : Game.Combat.Interfaces.ICombatAmmoMutator, Game.Combat.Interfaces.ICombatAmmoRefundProvider, Game.Combat.Interfaces.ICombatReloadProvider
{
    int GetReserveAmmo(string entityId,string ammoTypeId);
}
