using Game.Localization.Core;
namespace Game.Localization.Provider;
public interface LocalizationProvider { Language Language {get;} void SetLanguage(Language language); LocalizationResult Get(LocalizationKey key,IReadOnlyDictionary<string,object?>? args=null); LocalizationResult Get(LocalizedText text)=>Get(text.Key,text.Arguments); bool Contains(LocalizationKey key); IReadOnlyCollection<LocalizationEntry> AllEntries(); }
