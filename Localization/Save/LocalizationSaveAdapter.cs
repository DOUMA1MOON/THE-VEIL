using Game.Localization.Core;
namespace Game.Localization.Save;
public interface LocalizationSaveAdapter { Language? LoadLanguage(); void SaveLanguage(Language language); }
public sealed class InMemoryLocalizationSaveAdapter(Language? initial=null):LocalizationSaveAdapter { private Language? _value=initial; public Language? LoadLanguage()=>_value; public void SaveLanguage(Language language)=>_value=language; }
