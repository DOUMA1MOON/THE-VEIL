namespace Game.Nexus.Events;
using Game.Nexus.Core;
public abstract record NexusEvent(DateTimeOffset Timestamp);
public sealed record NexusInitializedEvent(DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusStateChangedEvent(NexusState Previous,NexusState Current,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusProtocolActivatedEvent(string ProtocolId,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusProtocolCompletedEvent(string ProtocolId,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusThreatDetectedEvent(string ThreatId,float Score,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusThreatResolvedEvent(string ThreatId,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusKnowledgeUpdatedEvent(string KnowledgeId,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusDecisionMadeEvent(string DecisionId,NexusActionKind Action,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusOrderReceivedEvent(string OrderId,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusOrderCompletedEvent(string OrderId,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusDialogueStartedEvent(string DialogueId,string ParticipantId,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusDialogueFinishedEvent(string DialogueId,string ParticipantId,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusPlayerObservedEvent(string PlayerId,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public sealed record NexusProtectionActivatedEvent(string ThreatId,DateTimeOffset Timestamp):NexusEvent(Timestamp);
public interface INexusEventSink { void Publish(NexusEvent e); }
public sealed class NexusEventBus:INexusEventSink
{
    private readonly HashSet<Action<NexusEvent>> _handlers=new();
    public IDisposable Subscribe(Action<NexusEvent> handler){if(handler is null)throw new ArgumentNullException(nameof(handler));_handlers.Add(handler);return new Subscription(this,handler);}
    public void Publish(NexusEvent e){foreach(var h in _handlers.ToArray())h(e);}
    private sealed class Subscription:IDisposable{NexusEventBus? o;readonly Action<NexusEvent> h;public Subscription(NexusEventBus o,Action<NexusEvent> h){this.o=o;this.h=h;}public void Dispose(){o?._handlers.Remove(h);o=null;}}
}
