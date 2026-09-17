namespace ToaGame.Settings.Events;
public sealed record SettingChanged(string Id, object OldValue, object NewValue);
public sealed record SettingsApplied(IReadOnlyDictionary<string,object> Values);
public sealed record SettingsReset(bool AllSettings);
