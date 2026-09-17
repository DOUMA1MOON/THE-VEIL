using Game.Combat.Events;

namespace Game.Combat.Integration;

public interface ICombatQuestSink
{
    void OnCombatEvent(CombatEvent combatEvent);
}

public sealed class QuestIntegration
{
    private readonly ICombatQuestSink? _sink;
    public QuestIntegration(ICombatQuestSink? sink = null) => _sink = sink;
    public void Publish(CombatEvent combatEvent) => _sink?.OnCombatEvent(combatEvent);
}
