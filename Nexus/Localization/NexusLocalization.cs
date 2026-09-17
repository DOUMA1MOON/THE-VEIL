namespace Game.Nexus.Localization;
public enum NexusLanguage { Russian, Uzbek, English }
public interface INexusLocalization { string Get(string key,NexusLanguage language); }
public sealed class DictionaryNexusLocalization:INexusLocalization
{
    private readonly Dictionary<(string,NexusLanguage),string> _texts=new();
    public void Add(string key,NexusLanguage language,string value){if(string.IsNullOrWhiteSpace(key)||value is null)throw new ArgumentException("Localization key/value required.");_texts[(key,language)]=value;}
    public string Get(string key,NexusLanguage language)=>_texts.TryGetValue((key,language),out var v)?v:key;
    public bool Has(string key,NexusLanguage language)=>_texts.ContainsKey((key,language));
}
