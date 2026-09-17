using Game.Quests.Core;

namespace Game.Quests.Persistence;

public sealed record QuestSaveData(
    int Version,
    IReadOnlyList<QuestStateSaveData> Quests,
    IReadOnlyDictionary<string, string>? GlobalFlags = null,
    IReadOnlyDictionary<string, QuestValue>? GlobalVariables = null,
    IReadOnlyList<QuestStateSaveData>? OrphanedQuests = null);

public sealed record QuestStateSaveData(string QuestId, QuestStateStatus Status, int CurrentStageIndex,
    IReadOnlyDictionary<string, QuestStageStateSaveData> Stages, IReadOnlyDictionary<string, string> Flags,
    IReadOnlyDictionary<string, QuestValue> Variables, DateTimeOffset? StartedAt, DateTimeOffset? CompletedAt);
public sealed record QuestStageStateSaveData(IReadOnlyDictionary<string, int> Progress, IReadOnlySet<string> CompletedObjectives);
public interface IQuestSaveSerializer { string Serialize(QuestSaveData data); QuestSaveData Deserialize(string json); }
