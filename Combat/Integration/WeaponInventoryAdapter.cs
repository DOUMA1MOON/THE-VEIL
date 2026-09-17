using Game.Combat.Interfaces;
using Game.Combat.Weapons;

namespace Game.Combat.Integration;

public sealed class WeaponInventoryAdapter : ICombatReloadProvider
{
    private readonly ICombatWeaponProvider _weapons;
    private readonly ICombatAmmoMutator? _ammo;
    public WeaponInventoryAdapter(ICombatWeaponProvider weapons, ICombatAmmoMutator? ammo = null) { _weapons = weapons ?? throw new System.ArgumentNullException(nameof(weapons)); _ammo = ammo; }
    public ICombatWeaponProvider Provider => _weapons;
    public bool TryConsumeAmmo(string entityId, string weaponId, int amount) => _ammo?.TryConsumeAmmo(entityId, weaponId, amount) ?? false;
    public bool TryReload(string entityId, string weaponId) => _ammo?.TryReload(entityId, weaponId) ?? false;
    public bool TryBeginReload(string entityId, string weaponId) => _ammo is not null;
    public bool TryCompleteReload(string entityId, string weaponId) => _ammo?.TryReload(entityId, weaponId) ?? false;
    public bool TryCancelReload(string entityId, string weaponId) => true;
}
