using Game.Dialogue.Data;
using Game.Dialogue.Localization;

namespace Game.Dialogue.Services;

public sealed class RequiredLocaleCoverage : IDialogueLocalizationCoverage
{
    private static readonly DialogueLanguage[] Required =
        [DialogueLanguage.Russian, DialogueLanguage.Uzbek, DialogueLanguage.English];

    private readonly IDialogueLocalization _localization;
    public RequiredLocaleCoverage(IDialogueLocalization localization) =>
        _localization = localization ?? throw new ArgumentNullException(nameof(localization));

    public void Validate(DialogueDefinition definition, IList<string> errors)
    {
        foreach (var node in definition.Nodes)
        {
            Check(node.Text.Key, $"{definition.Id}/{node.Id}/text");
            foreach (var choice in node.Choices)
                Check(choice.Text.Key, $"{definition.Id}/{node.Id}/{choice.Id}");
        }

        void Check(string key, string path)
        {
            foreach (var language in Required)
                if (!_localization.Contains(key, language))
                    errors.Add($"{path}: missing {language} localization for '{key}'.");
        }
    }
}