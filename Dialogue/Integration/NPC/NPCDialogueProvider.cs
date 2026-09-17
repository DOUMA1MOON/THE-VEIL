using Game.Dialogue.Services;
using Game.NPC.Interfaces;

namespace Game.Dialogue.Integration.NPC;

public sealed class NPCDialogueProvider : INPCDialogueProvider
{
    private readonly string _npcId;
    private readonly Func<NPCDialogueContext, string?> _resolver;
    public string NpcId => _npcId;
    public NPCDialogueProvider(string npcId, Func<NPCDialogueContext, string?> resolver)
    { _npcId = npcId ?? throw new ArgumentNullException(nameof(npcId)); _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver)); }
    public string? GetDialogueId(NPCDialogueContext context) => IsDialogueAvailable(context) ? _resolver(context) : null;
    public bool IsDialogueAvailable(NPCDialogueContext context) => _resolver(context) is not null;
}

public static class NPCDialogueContextFactory
{
    public static NPCDialogueContext Create(Game.NPC.Core.NPCController npc, string storyState, int knowledgeLevel, IReadOnlySet<string> completedQuestIds) =>
        new(npc.PlayerRelationship.Trust, npc.PlayerRelationship.Reputation, storyState, knowledgeLevel,
            new HashSet<string>(StringComparer.Ordinal), completedQuestIds);
}