using Game.Dialogue.Core;
using Game.Dialogue.Consequences;
using Game.Dialogue.Conditions;
using Game.Dialogue.Data;

namespace Game.Dialogue.Data;

public sealed class DialogueNodeDefinition
{
    public string Id { get; }
    public string SpeakerId { get; }
    public DialogueParticipantKind SpeakerKind { get; }
    public LocalizedDialogueText Text { get; }
    public IReadOnlyList<DialogueCondition> Conditions { get; }
    public IReadOnlyList<DialogueChoiceDefinition> Choices { get; }
    public string? NextNodeId { get; }
    public IReadOnlyList<DialogueConsequence> Consequences { get; }
    public DialogueNodeDefinition(
        string id, string speakerId, DialogueParticipantKind speakerKind, LocalizedDialogueText text,
        IEnumerable<DialogueCondition>? conditions = null,
        IEnumerable<DialogueChoiceDefinition>? choices = null,
        string? nextNodeId = null,
        IEnumerable<DialogueConsequence>? consequences = null)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(speakerId)) throw new ArgumentException("Node id and speaker are required.");
        Id = id; SpeakerId = speakerId; SpeakerKind = speakerKind; Text = text ?? throw new ArgumentNullException(nameof(text));
        Conditions = (conditions ?? []).ToList();
        Choices = (choices ?? []).ToList();
        NextNodeId = nextNodeId;
        Consequences = (consequences ?? []).ToList();
        if (Choices.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != Choices.Count)
            throw new ArgumentException("Choice ids must be unique.", nameof(choices));
    }
}