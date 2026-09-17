using Game.Dialogue.Consequences;
using Game.Dialogue.Conditions;

namespace Game.Dialogue.Data;

public sealed class DialogueChoiceDefinition
{
    public string Id { get; }
    public LocalizedDialogueText Text { get; }
    public IReadOnlyList<DialogueCondition> Conditions { get; }
    public IReadOnlyList<DialogueConsequence> Consequences { get; }
    public string? NextNodeId { get; }
    public bool IsCritical { get; }
    public DialogueChoiceDefinition(
        string id, LocalizedDialogueText text, IEnumerable<DialogueCondition>? conditions = null,
        IEnumerable<DialogueConsequence>? consequences = null, string? nextNodeId = null, bool isCritical = false)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Choice id is required.", nameof(id));
        Id = id; Text = text ?? throw new ArgumentNullException(nameof(text));
        Conditions = (conditions ?? []).ToList();
        Consequences = (consequences ?? []).ToList();
        NextNodeId = nextNodeId; IsCritical = isCritical;
    }
}