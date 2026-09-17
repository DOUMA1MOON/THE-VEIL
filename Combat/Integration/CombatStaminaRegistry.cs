using System;
using System.Collections.Generic;
using Game.Combat.Interfaces;

namespace Game.Combat.Integration;

/// <summary>Maps entity IDs to the existing Character/NPC stamina adapters. Combat stores no stamina values.</summary>
public sealed class CombatStaminaRegistry : ICombatStaminaProviderResolver
{
    private readonly Dictionary<string, ICombatStaminaProvider> _providers = new();
    public void Register(ICombatStaminaProvider provider, string entityId)
    {
        if (provider is null) throw new ArgumentNullException(nameof(provider));
        if (string.IsNullOrWhiteSpace(entityId)) throw new ArgumentException("Entity ID is required.", nameof(entityId));
        if (_providers.TryGetValue(entityId, out var existing))
        {
            if (ReferenceEquals(existing, provider)) return;
            throw new InvalidOperationException($"Stamina provider for '{entityId}' is already registered.");
        }
        _providers.Add(entityId, provider);
    }
    public bool Unregister(string entityId) => _providers.Remove(entityId);
    public bool TryGet(string entityId, out ICombatStaminaProvider provider) => _providers.TryGetValue(entityId, out provider!);
}
