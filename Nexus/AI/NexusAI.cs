namespace Game.Nexus.AI;
using Game.Nexus.Core;
using Game.Nexus.Decision;
using Game.Nexus.Events;
public sealed class NexusAI
{
    private readonly INexusDecisionEngine _decision;
    private readonly INexusEventSink _events;
    public NexusAI(INexusDecisionEngine decision,INexusEventSink events){_decision=decision??throw new ArgumentNullException(nameof(decision));_events=events??throw new ArgumentNullException(nameof(events));}
    public NexusDecision Evaluate(NexusDecisionContext context){var d=_decision.Decide(context);_events.Publish(new NexusDecisionMadeEvent(d.Id,d.Action,DateTimeOffset.UtcNow));return d;}
}
