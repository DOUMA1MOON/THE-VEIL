using ToaGame.Settings.Events; using ToaGame.Settings.Interfaces; using ToaGame.Settings.Validation;
namespace ToaGame.Settings.Core;
public sealed class SettingsManager {
 private readonly Dictionary<string,SettingDefinition> _definitions; private readonly SettingsValidator _validator; private readonly ISettingsStore _store; private readonly ISettingsEventSink? _events; private readonly List<ISettingApplier> _appliers; public SettingsState State {get;private set;}
 public SettingsManager(IEnumerable<SettingDefinition>? definitions=null,ISettingsStore? store=null,SettingsValidator? validator=null,ISettingsEventSink? events=null,IEnumerable<ISettingApplier>? appliers=null){
  _validator=validator??new(); var list=(definitions??DefaultSettings.All).ToList(); var definitionErrors=_validator.ValidateDefinitions(list); if(definitionErrors.Count>0)throw new InvalidOperationException(string.Join("\n",definitionErrors));
  _definitions=list.ToDictionary(x=>x.Id,StringComparer.Ordinal); _store=store??throw new ArgumentNullException(nameof(store)); _events=events; _appliers=(appliers??Array.Empty<ISettingApplier>()).ToList(); State=BuildDefaults(_definitions.Values); MergeLoaded(_store.Load()); Apply(); }
 public bool TrySet(string id,object value,bool confirmed=false){if(!_definitions.TryGetValue(id,out var d))return false;if(d.RequiresConfirmation&&!confirmed)return false;var v=new SettingValue(value);if(!_validator.TryValidate(d,v,out _))return false;var old=State.TryGet(id,out var ov)?ov.Value:d.DefaultValue;State[id]=v;_events?.Publish(new SettingChanged(id,old,value));Apply();Save();return true;}
 public bool Reset(string id,bool confirmed=true){if(!_definitions.TryGetValue(id,out var d))return false;return TrySet(id,d.DefaultValue,confirmed);}
 public void ResetDefaults(){State=BuildDefaults(_definitions.Values);_events?.Publish(new SettingsReset(true));Apply();Save();}
 public void Save()=>_store.Save(State);
 public void Reload(){State=BuildDefaults(_definitions.Values);MergeLoaded(_store.Load());Apply();}
 public IReadOnlyList<string> ValidateState(){var e=new List<string>();foreach(var d in _definitions.Values){if(!State.TryGet(d.Id,out var v)){e.Add($"Missing setting '{d.Id}'.");continue;}if(!_validator.TryValidate(d,v,out var err))e.Add(err);}foreach(var id in State.Values.Keys)if(!_definitions.ContainsKey(id))e.Add($"Unknown setting '{id}'.");return e;}
 private void Apply(){foreach(var a in _appliers)a.Apply(State);_events?.Publish(new SettingsApplied(State.Values.ToDictionary(x=>x.Key,x=>x.Value.Value)));}
 static SettingsState BuildDefaults(IEnumerable<SettingDefinition> ds){var s=new SettingsState();foreach(var d in ds)s[d.Id]=new SettingValue(d.DefaultValue);return s;}
 void MergeLoaded(SettingsState loaded){foreach(var p in loaded.Values)if(_definitions.TryGetValue(p.Key,out var d)&&_validator.TryValidate(d,p.Value,out _))State[p.Key]=p.Value;}
}
