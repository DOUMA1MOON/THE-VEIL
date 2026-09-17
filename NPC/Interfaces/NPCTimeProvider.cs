using System;

namespace Game.NPC.Interfaces;

public interface INPCTimeProvider
{
    int MinuteOfDay { get; }
    DayOfWeek DayOfWeek { get; }
    bool IsNight { get; }
}
