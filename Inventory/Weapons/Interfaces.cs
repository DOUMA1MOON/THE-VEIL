namespace Game.Inventory.Weapons;
public interface IWeaponDefinitionResolver { bool TryGetWeapon(string weaponId,out Game.Combat.Weapons.WeaponData weapon); }
