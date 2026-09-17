using System;
using Game.NPC.Core;

namespace Game.NPC.Schedule;

public sealed class NPCScheduleManager
{
    public NPCScheduleEntry? GetCurrent(NPCSchedule schedule, int minuteOfDay, DayOfWeek day, string? weatherKey = null)
    {
        if (schedule is null) throw new ArgumentNullException(nameof(schedule));
        NPCScheduleEntry? fallback = null;
        foreach (var entry in schedule.Entries)
        {
            if (!ScheduleEntryMatcher.Matches(entry, minuteOfDay, day, weatherKey)) continue;
            if (!string.IsNullOrWhiteSpace(entry.WeatherOverrideKey)) return entry;
            fallback ??= entry;
        }
        return fallback;
    }

    public NPCState MapActivity(NPCScheduleActivity activity) => activity switch
    {
        NPCScheduleActivity.Sleep => NPCState.Sleeping,
        NPCScheduleActivity.Work => NPCState.Working,
        NPCScheduleActivity.Eat => NPCState.Eating,
        NPCScheduleActivity.Rest => NPCState.Resting,
        NPCScheduleActivity.Patrol or NPCScheduleActivity.Travel => NPCState.Walking,
        NPCScheduleActivity.Quest => NPCState.QuestRelated,
        NPCScheduleActivity.Socialize => NPCState.Talking,
        _ => NPCState.Idle
    };
}
