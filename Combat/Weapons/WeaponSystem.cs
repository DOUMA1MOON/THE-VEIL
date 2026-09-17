using System;
using System.Collections.Generic;
using Game.Combat.Interfaces;

namespace Game.Combat.Weapons;

public sealed class WeaponSystem
{
    private readonly Dictionary<string, WeaponData> _definitions = new();
    private readonly Dictionary<(string Entity, string Weapon), long> _lastFire = new();
    private readonly Dictionary<(string Entity, string Weapon), long> _reloadUntil = new();
    private readonly ICombatWeaponProvider? _provider;
    public WeaponSystem(ICombatWeaponProvider? provider = null) => _provider = provider;
    public void Register(WeaponData weapon)
    {
        if (weapon is null) throw new ArgumentNullException(nameof(weapon));
        if (string.IsNullOrWhiteSpace(weapon.WeaponId)) throw new ArgumentException("Weapon ID is required.", nameof(weapon));
        if (_definitions.ContainsKey(weapon.WeaponId))
            throw new InvalidOperationException($"Weapon '{weapon.WeaponId}' is already registered. Unregister it before replacing the definition.");
        _definitions.Add(weapon.WeaponId, weapon);
    }
    public bool TryGet(string entityId, string? weaponId, out WeaponData weapon)
    {
        if (!string.IsNullOrWhiteSpace(weaponId) && _definitions.TryGetValue(weaponId, out weapon!)) return true;
        if (_provider?.TryGetCurrentWeapon(entityId, out weapon!) == true) return true;
        weapon = default!; return false;
    }
    public bool CanFire(string entityId, string weaponId, long timestamp, float cooldownSeconds)
    {
        timestamp = Core.CombatClock.ResolveTimestamp(timestamp);
        var key = (entityId, weaponId);
        if (_reloadUntil.TryGetValue(key, out var reload) && timestamp < reload) return false;
        return !_lastFire.TryGetValue(key, out var last) || timestamp - last >= (long)(MathF.Max(0f, cooldownSeconds) * 1000f);
    }
    public void MarkFired(string entityId, string weaponId, long timestamp) => _lastFire[(entityId, weaponId)] = Core.CombatClock.ResolveTimestamp(timestamp);
    public void BeginReload(string entityId, string weaponId, long timestamp, float reloadSeconds) => _reloadUntil[(entityId, weaponId)] = Core.CombatClock.SaturatingAdd(Core.CombatClock.ResolveTimestamp(timestamp), (long)(MathF.Max(0f, reloadSeconds) * 1000f));
    public bool IsReloading(string entityId, string weaponId, long timestamp) => _reloadUntil.TryGetValue((entityId, weaponId), out var until) && Core.CombatClock.ResolveTimestamp(timestamp) < until;
    public bool IsReloadReady(string entityId, string weaponId, long timestamp) => _reloadUntil.TryGetValue((entityId, weaponId), out var until) && Core.CombatClock.ResolveTimestamp(timestamp) >= until;
    public bool HasAmmoProvider => _provider is not null;
    public int GetAmmo(string entityId, string weaponId) => _provider?.GetAmmo(entityId, weaponId) ?? -1;
    public bool CompleteReload(string entityId, string weaponId, long timestamp)
    {
        timestamp = Core.CombatClock.ResolveTimestamp(timestamp);
        var key = (entityId, weaponId);
        if (!_reloadUntil.TryGetValue(key, out var until) || timestamp < until) return false;
        _reloadUntil.Remove(key);
        return true;
    }

    public bool TryCompleteReload(string entityId, string weaponId, long timestamp, Func<bool> commitAmmo)
    {
        timestamp = Core.CombatClock.ResolveTimestamp(timestamp);
        if (commitAmmo is null) throw new ArgumentNullException(nameof(commitAmmo));
        var key = (entityId, weaponId);
        if (!_reloadUntil.TryGetValue(key, out var until) || timestamp < until) return false;
        if (!commitAmmo()) return false;
        _reloadUntil.Remove(key);
        return true;
    }
    public bool CancelReload(string entityId, string weaponId) => _reloadUntil.Remove((entityId,weaponId));
    public IReadOnlyCollection<string> GetReloadingWeapons(string entityId)
    {
        if (string.IsNullOrWhiteSpace(entityId)) return Array.Empty<string>();
        var result = new List<string>();
        foreach (var key in _reloadUntil.Keys)
            if (key.Entity == entityId) result.Add(key.Weapon);
        return result;
    }

    public void UnregisterEntity(string entityId) { foreach (var key in new List<(string Entity, string Weapon)>(_lastFire.Keys)) if (key.Entity == entityId) _lastFire.Remove(key); foreach (var key in new List<(string Entity, string Weapon)>(_reloadUntil.Keys)) if (key.Entity == entityId) _reloadUntil.Remove(key); }
}
