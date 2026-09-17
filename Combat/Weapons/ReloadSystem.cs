using System;
using Game.Combat.Events;
using Game.Combat.Interfaces;

namespace Game.Combat.Weapons;

/// <summary>Combat owns reload timing; Inventory owns the actual ammunition transaction at completion.</summary>
public sealed class ReloadSystem
{
    private readonly WeaponSystem _weapons;
    private readonly ICombatAmmoMutator? _ammo;
    private readonly ICombatReloadProvider? _transaction;
    private readonly CombatEventBus _events;
    public ReloadSystem(WeaponSystem weapons, ICombatAmmoMutator? ammo, CombatEventBus events, ICombatReloadProvider? transaction = null)
    { _weapons = weapons ?? throw new ArgumentNullException(nameof(weapons)); _ammo = ammo; _transaction = transaction; _events = events ?? throw new ArgumentNullException(nameof(events)); if (_ammo is null && _transaction is null) throw new ArgumentException("An ammo mutator or reload transaction provider is required."); }

    public bool Complete(string entityId, string weaponId, long timestamp)
    {
        timestamp = Game.Combat.Core.CombatClock.ResolveTimestamp(timestamp);
        if (!_weapons.IsReloading(entityId, weaponId, timestamp) && !_weapons.IsReloadReady(entityId, weaponId, timestamp)) return false;
        bool CommitAmmo() => _transaction is not null ? _transaction.TryCompleteReload(entityId, weaponId) : _ammo!.TryReload(entityId, weaponId);
        if (!_weapons.TryCompleteReload(entityId, weaponId, timestamp, CommitAmmo)) return false;
        _events.Publish(new(CombatEventType.ReloadCompleted, entityId, WeaponId: weaponId, Timestamp: timestamp)); return true;
    }

    public bool Cancel(string entityId, string weaponId, long timestamp)
    {
        timestamp = Game.Combat.Core.CombatClock.ResolveTimestamp(timestamp);
        if (!_weapons.IsReloading(entityId, weaponId, timestamp) && !_weapons.IsReloadReady(entityId, weaponId, timestamp)) return false;
        if (_transaction is not null && !_transaction.TryCancelReload(entityId, weaponId)) return false;
        if (!_weapons.CancelReload(entityId, weaponId)) return false;
        _events.Publish(new(CombatEventType.ReloadCancelled, entityId, WeaponId: weaponId, Timestamp: timestamp)); return true;
    }

    public int CancelEntity(string entityId)
    {
        if (string.IsNullOrWhiteSpace(entityId)) return 0;
        var cancelled = 0;
        foreach (var weaponId in _weapons.GetReloadingWeapons(entityId))
        {
            if (Cancel(entityId, weaponId, long.MaxValue)) cancelled++;
        }
        return cancelled;
    }

    public bool TryReload(string entityId, string weaponId, long timestamp)
    {
        timestamp = Game.Combat.Core.CombatClock.ResolveTimestamp(timestamp);
        if (!_weapons.TryGet(entityId, weaponId, out var weapon)) return false;
        if (_weapons.IsReloading(entityId, weaponId, timestamp) || _weapons.IsReloadReady(entityId, weaponId, timestamp)) return false;
        if (_transaction is not null && !_transaction.TryBeginReload(entityId, weaponId)) return false;
        _weapons.BeginReload(entityId, weaponId, timestamp, weapon.ReloadTime);
        _events.Publish(new(CombatEventType.ReloadStarted, entityId, WeaponId: weaponId, Timestamp: timestamp)); return true;
    }
}
