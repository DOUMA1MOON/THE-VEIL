namespace Game.Localization.Core;
public sealed record LocalizationEntry(LocalizationKey Key,string Ru,string Uz,string En) { public string Text(Language language)=>language switch {Language.RU=>Ru,Language.UZ=>Uz,_=>En}; }
