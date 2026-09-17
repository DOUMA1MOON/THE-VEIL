using System;
using System.Collections.Generic;
using Game.Combat.Interfaces;

namespace Game.Combat.Core;

public sealed class CombatThreatSystem : ICombatThreatProvider
{
    private sealed class Entry { public float Value; public long LastUpdated; public Entry(float value, long updated) { Value = value; LastUpdated = updated; } }
    private readonly Dictionary<(string Source, string Target), Entry> _threat = new();
    private float _decayPerSecond = 2f;
    public float DecayPerSecond
    {
        get => _decayPerSecond;
        set => _decayPerSecond = float.IsFinite(value) ? MathF.Max(0f, value) : 0f;
    }
    public float GetThreat(string sourceId, string targetId, long timestamp = 0)
    {
        if (!_threat.TryGetValue((sourceId, targetId), out var e)) return 0f;
        Decay(e, CombatClock.ResolveTimestamp(timestamp));
        return e.Value;
    }
    public void AddThreat(string sourceId, string targetId, float amount) => AddThreat(sourceId, targetId, amount, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
    public void AddThreat(string sourceId, string targetId, float amount, long timestamp)
    {
        if (string.IsNullOrWhiteSpace(sourceId) || string.IsNullOrWhiteSpace(targetId) || !float.IsFinite(amount) || amount <= 0f) return;
        var now = CombatClock.ResolveTimestamp(timestamp);
        var key = (sourceId, targetId);
        if (!_threat.TryGetValue(key, out var e)) _threat[key] = e = new Entry(0f, now);
        Decay(e, now); e.Value = MathF.Max(0f, e.Value + amount); e.LastUpdated = now;
    }
    public void Remove(string sourceId, string targetId) => _threat.Remove((sourceId, targetId));
    public void Tick(long timestamp)
    {
        var now = CombatClock.ResolveTimestamp(timestamp);
        foreach (var key in new List<(string Source, string Target)>(_threat.Keys)) { var e = _threat[key]; Decay(e, now); if (e.Value <= 0f) _threat.Remove(key); }
    }
    private void Decay(Entry e, long timestamp)
    {
        if (timestamp <= e.LastUpdated || timestamp <= 0) return;
        e.Value = MathF.Max(0f, e.Value - DecayPerSecond * ((timestamp - e.LastUpdated) / 1000f));
        e.LastUpdated = timestamp;
    }
    public void ClearSource(string sourceId)
    {
        foreach (var key in new List<(string Source, string Target)>(_threat.Keys)) if (key.Source == sourceId) _threat.Remove(key);
    }
}
