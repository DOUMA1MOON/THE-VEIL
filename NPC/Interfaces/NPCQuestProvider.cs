namespace Game.NPC.Interfaces;

public interface INPCQuestProvider
{
    string NpcId { get; }
    IReadOnlyList<string> GetAvailableQuestIds(NPCQuestContext context);
    bool CanReceiveQuest(string questId, NPCQuestContext context);
    void OnQuestStateChanged(string questId, string state);
}

public sealed record NPCQuestContext(string StoryState, IReadOnlySet<string> CompletedQuestIds, IReadOnlySet<string> ActiveQuestIds, float Reputation);
