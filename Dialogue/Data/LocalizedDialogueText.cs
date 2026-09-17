using Game.Dialogue.Localization;

namespace Game.Dialogue.Data;

public sealed record LocalizedDialogueText(string Key)
{
    public string Resolve(IDialogueLocalization localization, DialogueLanguage language)
    {
        if (localization is null) throw new ArgumentNullException(nameof(localization));
        return localization.Get(Key, language);
    }
}