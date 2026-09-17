using System;
using System.Collections.Generic;
using Game.Combat.Interfaces;

namespace Game.Combat.Integration;

public sealed class CombatFactionRegistry : ICombatFactionProvider
{
    private readonly Dictionary<string, ICombatFactionProvider> _providers = new();
    public void Register(string entityId, ICombatFactionProvider provider)
    {
        if (string.IsNullOrWhiteSpace(entityId)) throw new ArgumentException("Entity ID is required.", nameof(entityId));
        if (provider is null) throw new ArgumentNullException(nameof(provider));
        if (_providers.TryGetValue(entityId, out var existing))
        {
            if (ReferenceEquals(existing, provider)) return;
            throw new InvalidOperationException($"Faction provider for '{entityId}' is already registered.");
        }
        _providers.Add(entityId, provider);
    }
    public bool Unregister(string entityId) => _providers.Remove(entityId);
    private bool Try(string id, out ICombatFactionProvider provider) => _providers.TryGetValue(id, out provider!);
    public string? GetFactionId(string entityId) => Try(entityId, out var p) ? p.GetFactionId(entityId) : null;
    public float GetRelation(string entityId, string otherFactionId) => Try(entityId, out var p) ? p.GetRelation(entityId, otherFactionId) : 0f;
    public bool IsFriendly(string sourceId, string targetId)
    {
        if (Try(sourceId, out var source)) return source.IsFriendly(sourceId, targetId);
        return Try(targetId, out var target) && target.IsFriendly(targetId, sourceId);
    }
    public bool IsHostile(string sourceId, string targetId)
    {
        if (Try(sourceId, out var source)) return source.IsHostile(sourceId, targetId);
        return Try(targetId, out var target) && target.IsHostile(targetId, sourceId);
    }
}
