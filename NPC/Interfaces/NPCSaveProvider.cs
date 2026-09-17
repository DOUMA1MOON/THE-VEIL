using Game.Characters.Data;
using Game.NPC.Relations;
using Game.NPC.Data;

namespace Game.NPC.Interfaces;

public interface INPCSaveProvider
{
    string NpcId { get; }
    NPCSaveData Capture();
    void Restore(NPCSaveData data);
}

public sealed record NPCSaveData(
    string NpcId, CharacterSaveData Character, string RegionId, string LocationId, string? PointOfInterestId, string? BuildingId,
    string State, string? ScheduleActivity, string? ScheduleDestinationId, float Trust, float Respect, float Fear, float Friendship, float Hostility, float Reputation,
    IReadOnlyList<NPCMemorySaveData> ImportantMemory, string StoryState, int KnowledgeLevel,
    IReadOnlySet<string> SecretFlags, float Hunger, float Thirst, float Fatigue, float Safety, float Social, NPCBackgroundSaveData? Background = null);

public sealed record NPCBackgroundSaveData(string BackgroundId, string OriginId, string OccupationHistoryId, string StoryRoleId);

public sealed record NPCMemorySaveData(string EventId, DateTimeOffset Timestamp, int Importance, string Source, string Result, string? SubjectId=null, string? Category=null);
