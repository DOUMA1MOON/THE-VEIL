using Game.Localization.Core;namespace Game.Localization.Languages;public static class SupportedLanguages{public static IReadOnlySet<Language> All=>Enum.GetValues<Language>().ToHashSet();}
