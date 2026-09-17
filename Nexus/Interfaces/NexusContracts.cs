namespace Game.Nexus.Interfaces;
using Game.Nexus.Core;
public interface INexusWorldContext
{
    bool IsAvailable(string objectId);
    bool IsRestricted(string objectId);
    bool IsDangerous(string objectId);
    bool TryGetPosition(string objectId,out Game.World.Core.WorldCoordinate position);
}
public interface INexusNpcContext
{
    bool Exists(string npcId);
    bool IsAlive(string npcId);
    bool TrySetState(string npcId,Game.NPC.Core.NPCState state);
    IReadOnlyList<string> ActiveNpcIds { get; }
}
public interface INexusInventoryContext
{
    bool HasItem(string itemId,int quantity=1);
    bool HasInstance(string instanceId);
}
public interface INexusQuestContext
{
    bool Start(string questId);
    bool Handle(Game.Quests.Events.QuestEvent e);
    bool TryGetState(string questId,out Game.Quests.Core.QuestState state);
}
public interface INexusCombatContext
{
    float GetThreat(string sourceId,string targetId);
}
public interface INexusDialogueContext { }
