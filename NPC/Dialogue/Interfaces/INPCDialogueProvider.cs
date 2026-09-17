namespace Game.NPC.Interfaces;

public interface INPCDialogueProvider
{
    string NpcId { get; }
    string? GetDialogueId(NPCDialogueContext context);
    bool IsDialogueAvailable(NPCDialogueContext context);
}

public sealed record NPCDialogueContext(
    float Trust,
    float Reputation,
    string StoryState,
    int KnowledgeLevel,
    IReadOnlySet<string> SecretFlags,
    IReadOnlySet<string> CompletedQuestIds);
