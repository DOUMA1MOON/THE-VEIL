namespace Game.Localization.Core;
public sealed record LocalizedText(LocalizationKey Key,IReadOnlyDictionary<string,object?>? Args=null) { public IReadOnlyDictionary<string,object?> Arguments=>Args??new Dictionary<string,object?>(); }
