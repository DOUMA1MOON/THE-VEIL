using System;
using System.Collections.Generic;

namespace Game.Combat.Core;

public sealed class CombatCooldown
{
    private readonly Dictionary<string, long> _next = new();

    public bool IsReady(string key, long timestamp)
    {
        if (string.IsNullOrWhiteSpace(key)) return false;
        return !_next.TryGetValue(key, out var readyAt) || CombatClock.ResolveTimestamp(timestamp) >= readyAt;
    }

    public void Set(string key, long timestamp, float seconds)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Cooldown key is required.", nameof(key));
        if (!float.IsFinite(seconds) || seconds < 0f) throw new ArgumentOutOfRangeException(nameof(seconds));
        var delta = (long)Math.Clamp((double)seconds * 1000d, 0d, long.MaxValue);
        _next[key] = CombatClock.SaturatingAdd(CombatClock.ResolveTimestamp(timestamp), delta);
    }

    public void Clear(string key)
    {
        if (!string.IsNullOrWhiteSpace(key)) _next.Remove(key);
    }
}
