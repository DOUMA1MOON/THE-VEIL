namespace Game.Nexus.Integration.Quests;
using Game.Nexus.Interfaces;
using Game.Quests.Core;
using Game.Quests.Events;
public sealed class NexusQuestIntegration:INexusQuestContext
{
    private readonly QuestManager _quests;
    public NexusQuestIntegration(QuestManager quests)=>_quests=quests??throw new ArgumentNullException(nameof(quests));
    public bool Start(string id)=>_quests.StartQuest(id);
    public bool Handle(QuestEvent e)=>_quests.HandleEvent(e);
    public bool TryGetState(string id,out QuestState state)=>_quests.TryGetState(id,out state!);
}
