namespace ToaGame.Settings.Core;
public sealed class SettingsState {
    private readonly Dictionary<string,SettingValue> _values = new(StringComparer.Ordinal);
    public IReadOnlyDictionary<string,SettingValue> Values => _values;
    public SettingValue this[string id] { get => _values[id]; set => _values[id]=value; }
    public bool TryGet(string id,out SettingValue value)=>_values.TryGetValue(id,out value);
    public SettingsState Clone(){var s=new SettingsState();foreach(var p in _values)s._values[p.Key]=p.Value;return s;}
}
