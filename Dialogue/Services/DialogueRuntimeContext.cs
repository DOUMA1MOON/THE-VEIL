using Game.Characters.Core;
using Game.Inventory.Interfaces;
using Game.NPC.Core;
using Game.Quests.Core;
using Game.World.Core;
using Game.Dialogue.Knowledge;
using Game.Dialogue.Events;

namespace Game.Dialogue.Services;

public class DialogueRuntimeContext
{
    public string PlayerId { get; init; } = "player";
    public string PrimaryNpcId { get; init; } = "";
    public Character? PlayerCharacter { get; init; }
    public IKnowledgeStore PlayerKnowledge { get; init; } = new KnowledgeStore();
    public Func<string, NPCController?>? NpcResolver { get; init; }
    public IInventoryQuestProvider? Inventory { get; init; }
    public QuestManager? Quests { get; init; }
    public IDialogueWorldState? World { get; init; }
    public IDialogueTimeProvider? Time { get; init; }
    public IDialogueCombatHistory? Combat { get; init; }
    public IDialogueReputationProvider? Reputation { get; init; }
    public IWorldReadService? WorldRegistry { get; init; }
}

public sealed class DialogueExecutionContext : DialogueRuntimeContext
{
    public Game.Dialogue.Events.IDialogueEventSink Events { get; init; } = new Events.DialogueEventBus();
}