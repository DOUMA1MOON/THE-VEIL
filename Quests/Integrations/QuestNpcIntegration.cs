using Game.Quests.Core;
using Game.Quests.Events;

namespace Game.Quests.Integrations;

public sealed class QuestNpcIntegration
{
    private readonly QuestManager _quests;
    public QuestNpcIntegration(QuestManager quests)=>_quests=quests??throw new ArgumentNullException(nameof(quests));
    public bool OnDialogueCompleted(string npcId,string? dialogueId=null)=>_quests.HandleEvent(new(QuestEventType.NpcDialogueCompleted,npcId,dialogueId));
    public bool OnNpcLocated(string npcId)=>_quests.HandleEvent(new(QuestEventType.NpcLocated,npcId));
    public bool OnNpcProtected(string npcId)=>_quests.HandleEvent(new(QuestEventType.NpcProtected,npcId));
    public bool OnEscortCompleted(string npcId)=>_quests.HandleEvent(new(QuestEventType.EscortCompleted,npcId));
}
