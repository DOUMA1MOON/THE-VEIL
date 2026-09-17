using Game.Combat.Events;
using Game.Quests.Core;
using Game.Quests.Events;

namespace Game.Quests.Integrations;

public sealed class QuestCombatIntegration
{
    private readonly QuestManager _quests;

    public QuestCombatIntegration(QuestManager quests)
        => _quests = quests ?? throw new ArgumentNullException(nameof(quests));

    public void OnCombatEvent(CombatEvent e)
    {
        if (e is null) throw new ArgumentNullException(nameof(e));

        var timestamp = e.Timestamp > 0
            ? DateTimeOffset.FromUnixTimeMilliseconds(e.Timestamp)
            : DateTimeOffset.UtcNow;

        if (e.Type is CombatEventType.EnemyDefeated or CombatEventType.NPCDefeated)
        {
            _quests.HandleEvent(new QuestEvent(
                QuestEventType.CombatTargetDefeated,
                e.TargetId,
                e.ActorId,
                1,
                e.SourceId,
                e.Reason,
                timestamp));
            return;
        }

        if (e.Type == CombatEventType.CombatCompleted)
        {
            _quests.HandleEvent(new QuestEvent(
                QuestEventType.EventSurvived,
                e.EncounterId ?? e.SourceId,
                e.ActorId,
                1,
                e.SourceId,
                e.Reason ?? "CombatCompleted",
                timestamp));
        }
    }
}
