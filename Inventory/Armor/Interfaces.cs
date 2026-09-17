namespace Game.Inventory.Armor;
public interface IArmorDefinitionResolver { bool TryGetArmor(string armorDefinitionId,out Game.Combat.Defense.ArmorData armor); }
