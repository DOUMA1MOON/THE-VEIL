using System;
using System.Collections.Generic;
using Game.Combat.Interfaces;

namespace Game.Combat.Integration;

/// <summary>One registration point for a combat entity. Adapters remain owners of authoritative state.</summary>
public sealed class CombatEntityRegistry : ICombatTargetLookup, ICombatTargetStateProvider
{
    private sealed record Entry(ICombatTarget Target, ICombatTargetStateProvider State);
    private readonly Dictionary<string, Entry> _entries = new();
    public void Register(ICombatTarget target, ICombatTargetStateProvider? stateProvider = null)
    {
        if (target is null) throw new ArgumentNullException(nameof(target));
        var state = stateProvider ?? target as ICombatTargetStateProvider ?? throw new ArgumentException("A state provider is required for the entity.", nameof(target));
        if (_entries.TryGetValue(target.EntityId, out var existing))
        {
            if (ReferenceEquals(existing.Target, target) && ReferenceEquals(existing.State, state)) return;
            throw new InvalidOperationException($"Combat entity '{target.EntityId}' is already registered. Unregister it before replacing the binding.");
        }
        _entries.Add(target.EntityId, new Entry(target, state));
    }
    public bool Unregister(string entityId) => _entries.Remove(entityId);
    public bool TryGet(string entityId, out ICombatTarget target) => TryGetTarget(entityId, out target);

    public bool TryGetTarget(string entityId, out ICombatTarget target) { if (_entries.TryGetValue(entityId, out var entry)) { target = entry.Target; return true; } target = default!; return false; }
    public bool TryGetCombatState(string entityId, out Core.CombatState state) { if (_entries.TryGetValue(entityId, out var entry)) return entry.State.TryGetCombatState(entityId, out state); state = Core.CombatState.Idle; return false; }
}
