using Game.Quests.Core;
using Game.Quests.Events;

namespace Game.Quests.Integrations;

public sealed class QuestWorldIntegration
{
    private readonly QuestManager _quests;
    public QuestWorldIntegration(QuestManager quests)=>_quests=quests??throw new ArgumentNullException(nameof(quests));
    public bool OnAreaEntered(string areaId)=>_quests.HandleEvent(new(QuestEventType.AreaEntered,areaId));
    public bool OnLocationVisited(string locationId)=>_quests.HandleEvent(new(QuestEventType.LocationVisited,locationId));
    public bool OnWorldObjectOpened(string objectId)=>_quests.HandleEvent(new(QuestEventType.WorldObjectOpened,objectId));
    public bool OnActionPerformed(string actionId,string? value=null)=>_quests.HandleEvent(new(QuestEventType.ActionPerformed,actionId,Value:value));
    public bool OnEvidenceFound(string evidenceId)=>_quests.HandleEvent(new(QuestEventType.EvidenceFound,evidenceId));
}
