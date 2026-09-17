using System;
using System.Collections.Generic;
using Game.Combat.Interfaces;

namespace Game.Combat.Integration;

public sealed class CombatPermissionRegistry : ICombatAttackPermissionProvider
{
    private readonly Dictionary<string, ICombatAttackPermissionProvider> _providers = new();
    public bool RequireExplicitPermission { get; set; } = true;
    public void Register(string entityId, ICombatAttackPermissionProvider provider)
    {
        if (string.IsNullOrWhiteSpace(entityId)) throw new ArgumentException("Entity ID is required.", nameof(entityId));
        if (provider is null) throw new ArgumentNullException(nameof(provider));
        if (_providers.TryGetValue(entityId, out var existing))
        {
            if (ReferenceEquals(existing, provider)) return;
            throw new InvalidOperationException($"Permission provider for '{entityId}' is already registered.");
        }
        _providers.Add(entityId, provider);
    }
    public bool Unregister(string entityId) => _providers.Remove(entityId);
    public bool CanAttack(string attackerId, string targetId) => _providers.TryGetValue(attackerId, out var p) ? p.CanAttack(attackerId, targetId) : !RequireExplicitPermission;
}
