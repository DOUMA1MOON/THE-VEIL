namespace ToaGame.Audio.Localization;
public static class AudioLanguages { public const string RU="ru", UZ="uz", EN="en"; public static string Normalize(string? language)=>language?.ToLowerInvariant() switch {UZ=>UZ,EN=>EN,_=>RU}; }
public interface IAudioLocalizationResolver { string CurrentLanguage { get; } bool TryResolveVoice(IReadOnlyDictionary<string,string> assets,string language,out string assetKey); }
public sealed class AudioLocalizationResolver : IAudioLocalizationResolver
{
    public string CurrentLanguage {get; private set;}=AudioLanguages.RU;
    public void SetLanguage(string language)=>CurrentLanguage=AudioLanguages.Normalize(language);
    public bool TryResolveVoice(IReadOnlyDictionary<string,string> assets,string language,out string assetKey){var requested=AudioLanguages.Normalize(language); if(assets.TryGetValue(requested,out assetKey!)&&!string.IsNullOrWhiteSpace(assetKey)) return true; assetKey=""; return false;}
}
