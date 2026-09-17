namespace Game.Combat.Core;

public static class CombatClock
{
    public static long ResolveTimestamp(long timestamp)
        => timestamp > 0 ? timestamp : System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public static long SaturatingAdd(long timestamp, long delta)
    {
        if (delta <= 0) return timestamp;
        if (timestamp >= long.MaxValue - delta) return long.MaxValue;
        return timestamp + delta;
    }
}
