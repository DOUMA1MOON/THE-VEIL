namespace ToaGame.Settings.Core;
public readonly record struct SettingValue(object Value) { public T As<T>() => Value is T t ? t : (T)Convert.ChangeType(Value, typeof(T), System.Globalization.CultureInfo.InvariantCulture); }
