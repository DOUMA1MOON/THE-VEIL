namespace Game.Dialogue.Events;

public abstract record DialogueEvent(DateTimeOffset Timestamp);
public sealed record DialogueStartedEvent(string DialogueId, string PrimaryNpcId, DateTimeOffset Timestamp) : DialogueEvent(Timestamp);
public sealed record DialogueNodeChangedEvent(string DialogueId, string NodeId, DateTimeOffset Timestamp) : DialogueEvent(Timestamp);
public sealed record DialogueChoiceShownEvent(string DialogueId, string NodeId, IReadOnlyList<string> ChoiceIds, DateTimeOffset Timestamp) : DialogueEvent(Timestamp);
public sealed record DialogueChoiceSelectedEvent(string DialogueId, string NodeId, string ChoiceId, DateTimeOffset Timestamp) : DialogueEvent(Timestamp);
public sealed record DialogueFinishedEvent(string DialogueId, string PrimaryNpcId, Core.DialogueEndReason Reason, DateTimeOffset Timestamp) : DialogueEvent(Timestamp);
public sealed record DialogueInterruptedEvent(string DialogueId, string PrimaryNpcId, DateTimeOffset Timestamp) : DialogueEvent(Timestamp);
public sealed record DialogueConditionFailedEvent(string DialogueId, string NodeId, string? ChoiceId, DateTimeOffset Timestamp) : DialogueEvent(Timestamp);
public sealed record DialogueCustomEvent(string EventId, string? SubjectId, DateTimeOffset Timestamp) : DialogueEvent(Timestamp);

public interface IDialogueEventSink
{
    void Publish(DialogueEvent @event);
    IDisposable Subscribe(Action<DialogueEvent> handler);
    void EmitCustom(string eventId, string? subjectId) =>
        Publish(new DialogueCustomEvent(eventId, subjectId, DateTimeOffset.UtcNow));
}

public sealed class DialogueEventBus : IDialogueEventSink
{
    private readonly HashSet<Action<DialogueEvent>> _handlers = new();
    public IDisposable Subscribe(Action<DialogueEvent> handler)
    {
        if (handler is null) throw new ArgumentNullException(nameof(handler));
        _handlers.Add(handler);
        return new Subscription(this, handler);
    }
    public void Publish(DialogueEvent @event)
    {
        foreach (var handler in _handlers.ToArray()) handler(@event);
    }
    private sealed class Subscription(DialogueEventBus owner, Action<DialogueEvent> handler) : IDisposable
    {
        private DialogueEventBus? _owner = owner;
        public void Dispose() { _owner?._handlers.Remove(handler); _owner = null; }
    }
}