using System;
using Game.Combat.Interfaces;

namespace Game.Combat.Core;

public sealed class CriticalHitResolver : ICombatCriticalHitResolver
{
    public bool Resolve(string attackerId, string attackId, long timestamp, float chance)
    {
        timestamp = CombatClock.ResolveTimestamp(timestamp);
        chance = Math.Clamp(chance, 0f, 1f);
        if (chance <= 0f) return false;
        if (chance >= 1f) return true;
        var hash = HashCode.Combine(attackerId, attackId, timestamp);
        var normalized = (uint)hash / (double)uint.MaxValue;
        return normalized < chance;
    }
}
