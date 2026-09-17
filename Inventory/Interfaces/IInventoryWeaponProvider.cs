using Game.Combat.Weapons;
namespace Game.Inventory.Interfaces;
public interface IInventoryWeaponProvider : Game.Combat.Interfaces.ICombatWeaponProvider
{
    bool TryEquipWeapon(string entityId,string instanceId);
    bool TryUnequipWeapon(string entityId,string instanceId);
    IReadOnlyList<string> GetAvailableWeaponInstanceIds(string entityId);
}
