namespace Game.Dialogue.Conversation;

public sealed class ConversationState
{
    public string DialogueId { get; }
    public string PrimaryNpcId { get; }
    public string CurrentNodeId { get; internal set; }
    public bool IsActive { get; internal set; }
    public HashSet<string> VisitedNodes { get; } = new(StringComparer.Ordinal);
    public HashSet<string> SelectedChoices { get; } = new(StringComparer.Ordinal);
    public ConversationState(string dialogueId, string primaryNpcId, string entryNodeId)
    {
        DialogueId = dialogueId; PrimaryNpcId = primaryNpcId; CurrentNodeId = entryNodeId; IsActive = true;
    }
}