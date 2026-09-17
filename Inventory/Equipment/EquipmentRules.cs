using Game.Inventory.Items;

namespace Game.Inventory.Core;

public sealed class EquipmentRules
{
    public bool CanEquip(ItemInstance item, EquipmentSlot slot)
    {
        if (item is null) return false;
        if (item.Definition.ItemType == ItemType.Weapon)
            return slot is EquipmentSlot.WeaponPrimary or EquipmentSlot.WeaponSecondary or EquipmentSlot.Melee;
        if (item.Definition.ItemType == ItemType.Armor)
        {
            if (!item.CustomData.TryGetValue("equipmentSlot", out var raw) || !Enum.TryParse<EquipmentSlot>(raw, true, out var declared))
                return slot == EquipmentSlot.Armor;
            return declared == slot;
        }
        return false;
    }
}
