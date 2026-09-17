namespace Game.NPC.Interfaces;

public interface INPCUIStateProvider
{
    NPCUIState GetState(string npcId);
}

public sealed record NPCUIState(string NpcId, string NameKey, string ProfessionKey, bool CanTalk, string InteractionStateKey, float Relationship, bool QuestAvailable);
