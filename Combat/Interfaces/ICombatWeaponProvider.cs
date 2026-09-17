using Game.Combat.Weapons;

namespace Game.Combat.Interfaces;

public interface ICombatWeaponProvider
{
    bool TryGetCurrentWeapon(string entityId, out WeaponData weapon);
    bool TryGetWeapon(string weaponId, out WeaponData weapon);
    int GetAmmo(string entityId, string weaponId);
}
