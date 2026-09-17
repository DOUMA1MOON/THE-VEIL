using Game.Dialogue.Data;

namespace Game.Dialogue.Services;

public static class DialogueValidator
{
    public static IReadOnlyList<string> Validate(DialogueDefinition definition, IDialogueLocalizationCoverage? localization = null)
    {
        var errors = new List<string>();
        var ids = definition.Nodes.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var node in definition.Nodes)
        {
            if (node.NextNodeId is not null && !ids.Contains(node.NextNodeId))
                errors.Add($"{definition.Id}/{node.Id}: missing next node '{node.NextNodeId}'.");
            foreach (var choice in node.Choices)
                if (choice.NextNodeId is not null && !ids.Contains(choice.NextNodeId))
                    errors.Add($"{definition.Id}/{node.Id}/{choice.Id}: missing next node '{choice.NextNodeId}'.");
        }
        localization?.Validate(definition, errors);
        return errors;
    }
}

public interface IDialogueLocalizationCoverage
{
    void Validate(DialogueDefinition definition, IList<string> errors);
}