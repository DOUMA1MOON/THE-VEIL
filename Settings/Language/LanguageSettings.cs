namespace ToaGame.Settings.Language;
public static class LanguageSettings { public static IReadOnlyList<string> Supported { get; }=new[]{"RU","UZ","EN"}; public static bool IsSupported(string value)=>Supported.Contains(value,StringComparer.Ordinal); }
public interface ILanguageSettingsBridge { void Apply(string language); }
