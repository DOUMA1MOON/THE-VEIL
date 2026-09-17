using Game.Localization.Core;
using Game.Localization.Provider;

namespace ToaGame.GameHost.Android;

internal sealed class HostLocalization
{
    private readonly InMemoryLocalizationProvider _provider;

    private HostLocalization(InMemoryLocalizationProvider provider)
    {
        _provider = provider;
    }

    public static HostLocalization Load(global::Android.Content.Res.AssetManager assets)
    {
        using var ru = assets.Open("Localization/Entries/ru.properties");
        using var uz = assets.Open("Localization/Entries/uz.properties");
        using var en = assets.Open("Localization/Entries/en.properties");

        var entries = PropertiesLocalizationLoader.Load(ru, uz, en);
        var language = LanguageExtensions.FromCode(global::Java.Util.Locale.Default?.Language);
        return new HostLocalization(new InMemoryLocalizationProvider(entries, Language.RU, language));
    }

    public string Text(string key) => _provider.Get(new LocalizationKey(key)).Text;
}
