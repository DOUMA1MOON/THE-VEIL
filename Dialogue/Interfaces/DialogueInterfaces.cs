namespace Game.Dialogue.Interfaces;

public interface IDialogueParticipant
{
    string Id { get; }
    Core.DialogueParticipantKind Kind { get; }
}

public interface IDialogueUI
{
    void ShowLine(string speakerId, string localizedText);
    void ShowChoices(IReadOnlyList<UI.DialogueChoiceViewModel> choices);
    void Close();
}

public interface IDialogueAudioSink
{
    void OnDialogueLineStarted(string dialogueId, string nodeId, string speakerId);
    void OnDialogueFinished(string dialogueId);
}

public interface IDialogueStateProvider
{
    Save.DialogueSaveData Capture();
    void Restore(Save.DialogueSaveData data);
}