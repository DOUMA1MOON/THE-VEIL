using System;

namespace Game.NPC.Spawn;

public sealed record NPCSpawnRequest(
    string RegionId,
    string LocationId,
    int PopulationBudget,
    int MinuteOfDay,
    bool IsNight,
    string WeatherKey,
    string StoryState,
    string? FactionId = null,
    string? Archetype = null,
    bool LocationAccessible = true,
    bool WeatherUnsafe = false,
    int AvailableSpawnSlots = 0,
    int ExistingNpcCount = 0,
    bool IsUniqueStoryNpc = false,
    bool UniqueNpcAlreadyActive = false)
{
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(RegionId)) throw new ArgumentException("Region ID is required.", nameof(RegionId));
        if (string.IsNullOrWhiteSpace(LocationId)) throw new ArgumentException("Location ID is required.", nameof(LocationId));
        if (string.IsNullOrWhiteSpace(WeatherKey)) throw new ArgumentException("Weather key is required.", nameof(WeatherKey));
        if (string.IsNullOrWhiteSpace(StoryState)) throw new ArgumentException("Story state is required.", nameof(StoryState));
        if (PopulationBudget < 0) throw new ArgumentOutOfRangeException(nameof(PopulationBudget));
        if (AvailableSpawnSlots < 0) throw new ArgumentOutOfRangeException(nameof(AvailableSpawnSlots));
        if (ExistingNpcCount < 0) throw new ArgumentOutOfRangeException(nameof(ExistingNpcCount));
        if (MinuteOfDay < 0 || MinuteOfDay > 1439) throw new ArgumentOutOfRangeException(nameof(MinuteOfDay));
    }
}
