using Game.Quests.Events;

namespace Game.Quests.Core;

public sealed class QuestObjective
{
    public string Id { get; }
    public ObjectiveType Type { get; }
    public QuestVisibility Visibility { get; }
    public ObjectiveProgressMode ProgressMode { get; }
    public int RequiredCount { get; }
    public string? TargetId { get; }
    public string? SecondaryTargetId { get; }
    public string? LocalizationKey { get; }
    public bool Optional { get; }
    public bool FailOnTargetDeath { get; }
    public QuestObjective(string id, ObjectiveType type, string? targetId = null, int requiredCount = 1,
        QuestVisibility visibility = QuestVisibility.Visible, ObjectiveProgressMode progressMode = ObjectiveProgressMode.Boolean,
        string? secondaryTargetId = null, string? localizationKey = null, bool optional = false, bool? failOnTargetDeath = null)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Objective id is required.", nameof(id));
        if (requiredCount < 1) throw new ArgumentOutOfRangeException(nameof(requiredCount));
        Id=id; Type=type; TargetId=targetId; RequiredCount=requiredCount; Visibility=visibility;
        ProgressMode=progressMode; SecondaryTargetId=secondaryTargetId; LocalizationKey=localizationKey; Optional=optional;
        FailOnTargetDeath=failOnTargetDeath ?? (type is ObjectiveType.TalkToNpc or ObjectiveType.FindNpc or ObjectiveType.ProtectNpc or ObjectiveType.EscortNpc);
    }
    public bool Matches(QuestEvent e)
    {
        if (!EventTypeMatches(e)) return false;
        if (!string.IsNullOrWhiteSpace(TargetId) && !string.Equals(TargetId,e.TargetId,StringComparison.Ordinal)) return false;
        if (!string.IsNullOrWhiteSpace(SecondaryTargetId) && !string.Equals(SecondaryTargetId,e.SecondaryTargetId,StringComparison.Ordinal)) return false;
        return true;
    }
    private bool EventTypeMatches(QuestEvent e) => Type switch
    {
        ObjectiveType.TalkToNpc => e.Type == QuestEventType.NpcDialogueCompleted,
        ObjectiveType.FindNpc => e.Type == QuestEventType.NpcLocated,
        ObjectiveType.FindItem => e.Type == QuestEventType.ItemAcquired,
        ObjectiveType.ItemLost => e.Type == QuestEventType.ItemRemoved,
        ObjectiveType.DeliverItem => e.Type == QuestEventType.ItemDelivered,
        ObjectiveType.ExploreArea => e.Type == QuestEventType.AreaEntered,
        ObjectiveType.VisitLocation => e.Type == QuestEventType.LocationVisited,
        ObjectiveType.DefeatTarget => e.Type == QuestEventType.CombatTargetDefeated,
        ObjectiveType.DefeatGroup => e.Type == QuestEventType.CombatTargetDefeated,
        ObjectiveType.ProtectNpc => e.Type == QuestEventType.NpcProtected,
        ObjectiveType.EscortNpc => e.Type == QuestEventType.EscortCompleted,
        ObjectiveType.CollectItems => e.Type == QuestEventType.ItemAcquired,
        ObjectiveType.FindEvidence => e.Type == QuestEventType.EvidenceFound,
        ObjectiveType.OpenObject => e.Type == QuestEventType.WorldObjectOpened,
        ObjectiveType.UseItem => e.Type == QuestEventType.ItemUsed,
        ObjectiveType.PerformAction => e.Type == QuestEventType.ActionPerformed,
        ObjectiveType.SurviveEvent => e.Type == QuestEventType.EventSurvived,
        ObjectiveType.ReachLocation => e.Type == QuestEventType.AreaEntered || e.Type == QuestEventType.LocationVisited,
        ObjectiveType.MakeChoice => e.Type == QuestEventType.ChoiceMade,
        ObjectiveType.CompleteQuest => e.Type == QuestEventType.QuestCompleted,
        ObjectiveType.WaitForEvent => e.Type == QuestEventType.Custom,
        _ => false
    };
}
