namespace Game.Quests.Events;

public enum QuestEventType
{
    NpcDialogueCompleted,NpcLocated,ItemAcquired,ItemRemoved,ItemDelivered,AreaEntered,LocationVisited,CombatTargetDefeated,
    NpcProtected,EscortCompleted,EvidenceFound,WorldObjectOpened,ItemUsed,ActionPerformed,EventSurvived,ChoiceMade,
    QuestCompleted,Custom
}
public sealed record QuestEvent(
    QuestEventType Type,
    string? TargetId=null,
    string? SecondaryTargetId=null,
    int Quantity=1,
    string? ActorId=null,
    string? Value=null,
    DateTimeOffset Timestamp=default)
{
    public DateTimeOffset EffectiveTimestamp => Timestamp==default?DateTimeOffset.UtcNow:Timestamp;
}
