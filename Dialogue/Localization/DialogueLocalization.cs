namespace Game.Dialogue.Localization;

public enum DialogueLanguage { Russian, Uzbek, English }

public interface IDialogueLocalization
{
    string Get(string key, DialogueLanguage language);
    bool Contains(string key, DialogueLanguage language);
}

public sealed class DictionaryDialogueLocalization : IDialogueLocalization
{
    private readonly Dictionary<(string, DialogueLanguage), string> _texts = new();
    public void Add(string key, DialogueLanguage language, string value)
    {
        if (string.IsNullOrWhiteSpace(key) || value is null)
            throw new ArgumentException("Localization key/value required.");
        _texts[(key, language)] = value;
    }
    public bool Contains(string key, DialogueLanguage language) => _texts.ContainsKey((key, language));
    public string Get(string key, DialogueLanguage language) =>
        _texts.TryGetValue((key, language), out var value) ? value : key;
}