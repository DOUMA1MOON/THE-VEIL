using Game.Dialogue.Data;
using Game.Dialogue.Services;
using Game.Dialogue.UI;

namespace Game.Dialogue.Conversation;

public sealed class DialogueSession
{
    private readonly DialogueDefinition _definition;
    private readonly DialogueRuntimeContext _runtime;
    private readonly Events.IDialogueEventSink _events;
    public ConversationState State { get; }
    public DialogueNodeDefinition CurrentNode => _definition.Nodes.First(x => x.Id == State.CurrentNodeId);

    internal DialogueSession(DialogueDefinition definition, DialogueRuntimeContext runtime, Events.IDialogueEventSink events)
    {
        _definition = definition; _runtime = runtime; _events = events;
        State = new ConversationState(definition.Id, runtime.PrimaryNpcId, definition.EntryNodeId);
    }

    public string ResolveCurrentText(Localization.IDialogueLocalization localization, Localization.DialogueLanguage language) =>
        CurrentNode.Text.Resolve(localization, language);

    public IReadOnlyList<DialogueChoiceViewModel> GetAvailableChoices(Localization.IDialogueLocalization localization, Localization.DialogueLanguage language)
    {
        var context = new Conditions.DialogueEvaluationContext(_runtime);
        return CurrentNode.Choices.Where(x => x.Conditions.All(c => c.Evaluate(context)))
            .Select(x => new DialogueChoiceViewModel(x.Id, x.Text.Resolve(localization, language), x.IsCritical)).ToList();
    }

    internal void EnterCurrentNode()
    {
        var node = CurrentNode;
        var context = new Conditions.DialogueEvaluationContext(_runtime);
        if (!node.Conditions.All(c => c.Evaluate(context)))
        {
            _events.Publish(new Events.DialogueConditionFailedEvent(State.DialogueId, node.Id, null, DateTimeOffset.UtcNow));
            State.IsActive = false;
            return;
        }
        State.VisitedNodes.Add(node.Id);
        foreach (var effect in node.Consequences) effect.Apply((Services.DialogueExecutionContext)_runtime);
        _events.Publish(new Events.DialogueNodeChangedEvent(State.DialogueId, node.Id, DateTimeOffset.UtcNow));
    }

    internal bool SelectChoice(string choiceId)
    {
        var choice = CurrentNode.Choices.FirstOrDefault(x => x.Id == choiceId);
        if (choice is null) return false;
        var context = new Conditions.DialogueEvaluationContext(_runtime);
        if (!choice.Conditions.All(c => c.Evaluate(context)))
        {
            _events.Publish(new Events.DialogueConditionFailedEvent(State.DialogueId, CurrentNode.Id, choiceId, DateTimeOffset.UtcNow));
            return false;
        }
        foreach (var effect in choice.Consequences) effect.Apply((Services.DialogueExecutionContext)_runtime);
        State.SelectedChoices.Add(choice.Id);
        _events.Publish(new Events.DialogueChoiceSelectedEvent(State.DialogueId, CurrentNode.Id, choice.Id, DateTimeOffset.UtcNow));
        if (choice.NextNodeId is null)
        {
            if (CurrentNode.NextNodeId is null) State.IsActive = false;
            else State.CurrentNodeId = CurrentNode.NextNodeId;
        }
        else State.CurrentNodeId = choice.NextNodeId;
        if (State.IsActive) EnterCurrentNode();
        return true;
    }

    public bool Advance()
    {
        if (!State.IsActive) return false;
        if (CurrentNode.Choices.Count > 0) return false;
        if (CurrentNode.NextNodeId is null) { State.IsActive = false; return true; }
        State.CurrentNodeId = CurrentNode.NextNodeId;
        EnterCurrentNode();
        return true;
    }

    public void Interrupt() => State.IsActive = false;
}