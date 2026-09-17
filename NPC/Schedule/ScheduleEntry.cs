using System;

namespace Game.NPC.Schedule;

public static class ScheduleEntryMatcher
{
    public static bool Matches(NPCScheduleEntry entry, int minuteOfDay, DayOfWeek day = DayOfWeek.Monday, string? weatherKey = null)
    {
        if (entry is null) throw new ArgumentNullException(nameof(entry));
        if (minuteOfDay < 0 || minuteOfDay > 1439) return false;

        // For an overnight entry (e.g. 22:00-02:00), the after-midnight portion
        // belongs to the day on which the entry started.
        var overnight = entry.StartMinute > entry.EndMinute;
        var dayMatches = entry.Days is null || entry.Days.Contains(day);
        if (overnight && minuteOfDay < entry.EndMinute && entry.Days is not null)
        {
            var previousDay = day == DayOfWeek.Sunday ? DayOfWeek.Saturday : day - 1;
            dayMatches = entry.Days.Contains(previousDay);
        }
        if (!dayMatches) return false;
        if (!string.IsNullOrWhiteSpace(entry.WeatherOverrideKey) &&
            !string.Equals(entry.WeatherOverrideKey, weatherKey, StringComparison.Ordinal)) return false;

        return entry.StartMinute <= entry.EndMinute
            ? minuteOfDay >= entry.StartMinute && minuteOfDay < entry.EndMinute
            : minuteOfDay >= entry.StartMinute || minuteOfDay < entry.EndMinute;
    }
}
