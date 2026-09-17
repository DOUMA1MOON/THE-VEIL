using Game.Dialogue.Data;
using Game.Dialogue.Localization;

namespace Game.Dialogue.Tests;

public static class DialogueInvariantTests
{
    public static void ValidateRepository(IDialogueRepository repository, IDialogueLocalizationCoverage? coverage = null)
    {
        foreach (var dialogue in repository.All)
        {
            var errors = Services.DialogueValidator.Validate(dialogue, coverage);
            if (errors.Count > 0) throw new InvalidOperationException(string.Join(Environment.NewLine, errors));
        }
    }
}