namespace Game.Quests.Localization;

public enum QuestLanguage { Russian, Uzbek, English }
public interface IQuestLocalization
{
    string Get(string key,QuestLanguage language);
}
public sealed class DictionaryQuestLocalization : IQuestLocalization
{
    private readonly Dictionary<(string,QuestLanguage),string> _texts=new();
    public void Add(string key,QuestLanguage language,string value)
    {
        if(string.IsNullOrWhiteSpace(key)||value is null)throw new ArgumentException("Localization key/value required.");
        _texts[(key,language)]=value;
    }
    public string Get(string key,QuestLanguage language)=>_texts.TryGetValue((key,language),out var v)?v:key;
}
