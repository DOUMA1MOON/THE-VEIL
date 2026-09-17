using Game.Inventory.Items;
namespace Game.Inventory.Interfaces;
public interface IInventoryAccessPolicy { bool CanAdd(string ownerId,ItemDefinition definition); bool CanRemove(string ownerId,ItemInstance item); bool CanEquip(string ownerId,ItemInstance item,EquipmentSlot slot); bool CanUse(string ownerId,ItemInstance item); }
