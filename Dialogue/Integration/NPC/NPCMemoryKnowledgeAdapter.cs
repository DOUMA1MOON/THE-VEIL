using Game.Dialogue.Knowledge;
using Game.Dialogue.Core;
using Game.NPC.Relations;

namespace Game.Dialogue.Integration.NPC;

public static class NPCMemoryKnowledgeAdapter
{
    public static KnowledgeRecord ToKnowledge(NPCMemoryEvent memory, KnowledgeType type, string subjectId, KnowledgeTruthStatus status) =>
        new(memory.EventId, type, subjectId, status, memory.Source, Math.Clamp(memory.Importance / 100f, 0f, 1f), memory.Timestamp);
}