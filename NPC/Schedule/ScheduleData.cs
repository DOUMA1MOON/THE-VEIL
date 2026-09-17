using System;
using System.Collections.Generic;
using Game.NPC.Core;

namespace Game.NPC.Schedule;

public sealed class NPCSchedule
{
    public IReadOnlyList<NPCScheduleEntry> Entries { get; }
    public string TimeZoneKey { get; }

    public NPCSchedule(IReadOnlyList<NPCScheduleEntry> entries, string timeZoneKey = "world.default")
    {
        Entries = entries ?? throw new ArgumentNullException(nameof(entries));
        TimeZoneKey = string.IsNullOrWhiteSpace(timeZoneKey) ? throw new ArgumentException("TimeZoneKey is required.", nameof(timeZoneKey)) : timeZoneKey.Trim();
        foreach (var entry in Entries) entry.Validate();
    }
}

public sealed record NPCScheduleEntry(int StartMinute, int EndMinute, NPCScheduleActivity Activity, string DestinationId, bool CanInterrupt = true, IReadOnlySet<DayOfWeek>? Days = null, string? WeatherOverrideKey = null)
{
    public void Validate()
    {
        if (StartMinute < 0 || StartMinute > 1439) throw new ArgumentOutOfRangeException(nameof(StartMinute));
        if (EndMinute < 0 || EndMinute > 1439) throw new ArgumentOutOfRangeException(nameof(EndMinute));
        if (!Enum.IsDefined(Activity)) throw new ArgumentOutOfRangeException(nameof(Activity));
        if (DestinationId is null) throw new ArgumentNullException(nameof(DestinationId));
        if (Days is not null)
            foreach (var day in Days) if (!Enum.IsDefined(day)) throw new ArgumentOutOfRangeException(nameof(Days));
    }
}
