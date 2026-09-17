using Game.Dialogue.Core;
using Game.Dialogue.Knowledge;

namespace Game.Dialogue.Save;

public sealed record DialogueSaveData(
    int Version,
    IReadOnlyList<DialogueConversationSaveData> Conversations,
    IReadOnlyList<KnowledgeRecord> PlayerKnowledge);

public sealed record DialogueConversationSaveData(
    string DialogueId,
    string PrimaryNpcId,
    string CurrentNodeId,
    bool IsActive,
    IReadOnlySet<string> VisitedNodes,
    IReadOnlySet<string> SelectedChoices);

public interface IDialogueSaveSerializer
{
    string Serialize(DialogueSaveData data);
    DialogueSaveData Deserialize(string json);
}