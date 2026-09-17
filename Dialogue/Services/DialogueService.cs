using Game.Dialogue.Conversation;
using Game.Dialogue.Data;
using Game.Dialogue.Events;
using Game.Dialogue.Localization;
using Game.Dialogue.Core;

namespace Game.Dialogue.Services;

public sealed class DialogueService
{
    private readonly IDialogueRepository _repository;
    private readonly IDialogueEventSink _events;
    public DialogueService(IDialogueRepository repository, IDialogueEventSink events)
    { _repository = repository ?? throw new ArgumentNullException(nameof(repository)); _events = events ?? throw new ArgumentNullException(nameof(events)); }

    public bool TryStart(string dialogueId, DialogueRuntimeContext runtime, out DialogueSession? session)
    {
        session = null;
        if (runtime is null) throw new ArgumentNullException(nameof(runtime));
        if (!_repository.TryGet(dialogueId, out var definition)) return false;
        if (runtime.NpcResolver?.Invoke(runtime.PrimaryNpcId) is { State: Game.NPC.Core.NPCState.Dead or Game.NPC.Core.NPCState.Unavailable }) return false;
        var exec = runtime as DialogueExecutionContext ?? new DialogueExecutionContext
        {
            PlayerId = runtime.PlayerId, PrimaryNpcId = runtime.PrimaryNpcId, PlayerCharacter = runtime.PlayerCharacter,
            PlayerKnowledge = runtime.PlayerKnowledge, NpcResolver = runtime.NpcResolver, Inventory = runtime.Inventory,
            Quests = runtime.Quests, World = runtime.World, Time = runtime.Time, Combat = runtime.Combat,
            Reputation = runtime.Reputation, WorldRegistry = runtime.WorldRegistry, Events = _events
        };
        session = new DialogueSession(definition, exec, _events);
        session.EnterCurrentNode();
        if (session.State.IsActive)
            _events.Publish(new DialogueStartedEvent(dialogueId, runtime.PrimaryNpcId, DateTimeOffset.UtcNow));
        return session.State.IsActive;
    }

    public void Finish(DialogueSession session, DialogueEndReason reason)
    {
        if (session is null) throw new ArgumentNullException(nameof(session));
        session.Interrupt();
        _events.Publish(new DialogueFinishedEvent(session.State.DialogueId, session.State.PrimaryNpcId, reason, DateTimeOffset.UtcNow));
    }
}