namespace Game.Localization.Core;
public sealed record LocalizationResult(string Text,bool UsedFallback,Language Requested,Language Resolved);
