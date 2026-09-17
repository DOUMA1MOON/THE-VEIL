using Game.Combat.Defense;
namespace Game.Inventory.Interfaces;
public interface IInventoryEquipmentProvider : Game.Combat.Interfaces.ICombatEquipmentProvider
{
    string? GetEquippedInstanceId(string entityId,EquipmentSlot slot);
    bool TryEquip(string entityId,string instanceId,EquipmentSlot slot);
    bool TryUnequip(string entityId,EquipmentSlot slot);
}
