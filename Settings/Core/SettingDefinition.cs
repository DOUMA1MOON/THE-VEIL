namespace ToaGame.Settings.Core;
public enum SettingType { Float, Int, Bool, String, Enum }
public sealed record SettingDefinition(string Id, string Category, SettingType Type, object DefaultValue, object? Minimum=null, object? Maximum=null, IReadOnlyList<string>? AllowedValues=null, bool RequiresConfirmation=false);
