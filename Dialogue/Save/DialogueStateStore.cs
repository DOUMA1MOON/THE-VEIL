using Game.Dialogue.Conversation;
using Game.Dialogue.Knowledge;

namespace Game.Dialogue.Save;

public sealed class DialogueStateStore : Interfaces.IDialogueStateProvider
{
    private readonly List<DialogueConversationSaveData> _conversations = new();
    private readonly IKnowledgeStore _playerKnowledge;

    public DialogueStateStore(IKnowledgeStore playerKnowledge)
        => _playerKnowledge = playerKnowledge ?? throw new ArgumentNullException(nameof(playerKnowledge));

    public void CaptureSession(DialogueSession session)
    {
        if (session is null) throw new ArgumentNullException(nameof(session));
        var state = session.State;
        var snapshot = new DialogueConversationSaveData(
            state.DialogueId, state.PrimaryNpcId, state.CurrentNodeId, state.IsActive,
            state.VisitedNodes.ToHashSet(StringComparer.Ordinal),
            state.SelectedChoices.ToHashSet(StringComparer.Ordinal));

        _conversations.RemoveAll(x => x.DialogueId == state.DialogueId && x.PrimaryNpcId == state.PrimaryNpcId);
        _conversations.Add(snapshot);
    }

    public DialogueSaveData Capture() =>
        new(1, _conversations.ToList(), _playerKnowledge.Records.ToList());

    public void Restore(DialogueSaveData data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        _conversations.Clear();
        _conversations.AddRange(data.Conversations);
        foreach (var record in _playerKnowledge.Records.ToList())
            _playerKnowledge.Forget(record.Id);
        foreach (var record in data.PlayerKnowledge)
            _playerKnowledge.Learn(record);
    }

    public IReadOnlyList<DialogueConversationSaveData> Conversations => _conversations;
}