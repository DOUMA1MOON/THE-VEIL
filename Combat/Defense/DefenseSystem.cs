using System;
using System.Collections.Generic;
using Game.Combat.Damage;
using Game.Combat.Interfaces;

namespace Game.Combat.Defense;

public sealed class DefenseSystem : ICombatDefenseProvider
{
    private readonly Dictionary<string, DefenseProfile> _profiles = new();
    private readonly ICombatCriticalHitResolver _resolver;
    public DefenseSystem(ICombatCriticalHitResolver? resolver = null) => _resolver = resolver ?? new Core.CriticalHitResolver();
    public void Register(string entityId, DefenseProfile profile)
    {
        if (string.IsNullOrWhiteSpace(entityId)) throw new ArgumentException("Entity ID is required.", nameof(entityId));
        if (profile is null) throw new ArgumentNullException(nameof(profile));
        profile.Validate();
        if (_profiles.TryGetValue(entityId, out var existing))
        {
            if (ReferenceEquals(existing, profile)) return;
            throw new InvalidOperationException($"Defense profile for '{entityId}' is already registered.");
        }
        _profiles.Add(entityId, profile);
    }
    public bool Unregister(string entityId) => _profiles.Remove(entityId);
    public bool TryGet(string entityId, out DefenseProfile profile) => _profiles.TryGetValue(entityId, out profile!);
    public bool SetBlocking(string entityId, bool enabled) => _profiles.TryGetValue(entityId, out var p) && (p.IsBlocking = enabled) == enabled;
    public bool TryDodge(string entityId, long timestamp, long durationMs = 250) { timestamp = Core.CombatClock.ResolveTimestamp(timestamp); if (!_profiles.TryGetValue(entityId, out var p)) return false; p.DodgeUntil = Math.Max(p.DodgeUntil, Core.CombatClock.SaturatingAdd(timestamp, Math.Max(1, durationMs))); return true; }
    public bool TryParry(string entityId, long timestamp, long durationMs = 180) { timestamp = Core.CombatClock.ResolveTimestamp(timestamp); if (!_profiles.TryGetValue(entityId, out var p)) return false; p.ParryUntil = Math.Max(p.ParryUntil, Core.CombatClock.SaturatingAdd(timestamp, Math.Max(1, durationMs))); return true; }

    public DefenseResult Evaluate(string targetId, DamageRequest request)
    {
        if (!_profiles.TryGetValue(targetId, out var p)) return new(1f);
        if (p.IsInvulnerable || p.IsProtected) return new(0f, IsLethal: false);
        var resistance = 1f;
        if (p.Resistances.Multipliers.TryGetValue(request.DamageType, out var rm)) resistance *= Math.Clamp(rm, 0f, 1f);
        if (p.Armor.Resistances.TryGetValue(request.DamageType, out var ar)) resistance *= Math.Clamp(ar, 0f, 1f);
        var penetration = MathF.Max(0f, request.Penetration);
        var flat = MathF.Max(0f, p.Armor.FlatReduction - penetration);
        var blocked = p.IsBlocking;
        var dodged = request.Timestamp <= p.DodgeUntil || (p.DodgeChance > 0f && _resolver.Resolve(targetId, "dodge", request.Timestamp, p.DodgeChance));
        var parried = !dodged && (request.Timestamp <= p.ParryUntil || (blocked && p.ParryChance > 0f && _resolver.Resolve(targetId, "parry", request.Timestamp, p.ParryChance)));
        var modifier = Math.Clamp(p.DefenseMultiplier, 0f, 10f) * resistance * (blocked ? Math.Clamp(p.BlockMultiplier, 0f, 1f) : 1f);
        if (dodged || parried) modifier = 0f;
        return new(modifier, blocked, dodged, parried, p.AllowLethal, flat, resistance, p.KnockdownThreshold);
    }
}

public sealed class DefenseActionSystem
{
    private readonly DefenseSystem _defense;
    public DefenseActionSystem(DefenseSystem defense) => _defense = defense ?? throw new ArgumentNullException(nameof(defense));
    public bool SetBlock(string entityId, bool enabled) => _defense.SetBlocking(entityId, enabled);
    public bool Dodge(string entityId, long timestamp, long durationMs = 250) => _defense.TryDodge(entityId, timestamp, durationMs);
    public bool Parry(string entityId, long timestamp, long durationMs = 180) => _defense.TryParry(entityId, timestamp, durationMs);
}

public sealed class DefenseProfile
{
    public ArmorData Armor { get; init; } = new();
    public ResistanceData Resistances { get; init; } = new();
    public bool IsBlocking { get; set; }
    public float BlockMultiplier { get; set; } = .5f;
    public float DefenseMultiplier { get; set; } = 1f;
    public float DodgeChance { get; set; }
    public float ParryChance { get; set; }
    public bool IsInvulnerable { get; set; }
    public bool IsProtected { get; set; }
    public bool AllowLethal { get; set; } = true;
    public float KnockdownThreshold { get; set; }
    public long DodgeUntil { get; set; }
    public long ParryUntil { get; set; }

    public void Validate()
    {
        if (!float.IsFinite(BlockMultiplier)) BlockMultiplier = 0.5f;
        if (!float.IsFinite(DefenseMultiplier)) DefenseMultiplier = 1f;
        if (!float.IsFinite(DodgeChance)) DodgeChance = 0f;
        if (!float.IsFinite(ParryChance)) ParryChance = 0f;
        if (!float.IsFinite(KnockdownThreshold)) KnockdownThreshold = 0f;
        BlockMultiplier = Math.Clamp(BlockMultiplier, 0f, 1f);
        DefenseMultiplier = Math.Clamp(DefenseMultiplier, 0f, 10f);
        DodgeChance = Math.Clamp(DodgeChance, 0f, 1f);
        ParryChance = Math.Clamp(ParryChance, 0f, 1f);
        KnockdownThreshold = MathF.Max(0f, KnockdownThreshold);
    }
}
