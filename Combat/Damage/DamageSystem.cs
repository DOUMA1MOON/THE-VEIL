using System;
using System.Collections.Generic;
using Game.Combat.Attack;
using Game.Combat.Data;
using Game.Combat.Interfaces;

namespace Game.Combat.Damage;

public sealed class DamageSystem
{
    private readonly ICombatDefenseProvider _defense;
    private readonly Dictionary<string, ICombatDamageReceiver> _receivers = new();
    private readonly ICombatStatusModifierProvider? _status;
    public DamageSystem(ICombatDefenseProvider defense, ICombatStatusModifierProvider? status = null) { _defense = defense ?? throw new ArgumentNullException(nameof(defense)); _status = status; }
    public void Register(string entityId, ICombatDamageReceiver receiver)
    {
        if (string.IsNullOrWhiteSpace(entityId)) throw new ArgumentException("Entity ID is required.", nameof(entityId));
        if (receiver is null) throw new ArgumentNullException(nameof(receiver));
        if (_receivers.TryGetValue(entityId, out var existing))
        {
            if (ReferenceEquals(existing, receiver)) return;
            throw new InvalidOperationException($"Damage receiver for '{entityId}' is already registered.");
        }
        _receivers.Add(entityId, receiver);
    }
    public bool CanApply(DamageRequest request) => _receivers.TryGetValue(request.TargetId, out var receiver) && receiver.CanReceiveDamage(request);
    public bool Unregister(string entityId) => _receivers.Remove(entityId);
    public bool TryApply(DamageRequest request, AttackData attack, CombatStats attackerStats, CombatRules rules, float distanceModifier, float statusModifier, float hitZoneModifier, out DamageResult result)
    {
        result = default!;
        if (!_receivers.TryGetValue(request.TargetId, out var receiver) || !receiver.CanReceiveDamage(request)) return false;
        var defense = _defense.Evaluate(request.TargetId, request);
        var externalStatus = _status?.GetDamageModifier(request.SourceId, request.TargetId, request.DamageType) ?? 1f;
        result = DamageCalculator.Calculate(request, attack, defense, attackerStats, rules, distanceModifier, statusModifier * externalStatus, hitZoneModifier);
        var applied = receiver.ApplyDamage(request, result);
        if (applied && receiver is ICombatTarget target)
        {
            // The receiver is authoritative for the actual outcome. This is what allows
            // normal Characters/NPCs to die when their health reaches zero, while a
            // non-lethal policy is enforced by the adapter before health is changed.
            result = result with { Lethal = !target.IsAlive };
        }
        return applied;
    }
}
