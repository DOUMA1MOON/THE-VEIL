using ToaGame.Settings.Core;
using ToaGame.Settings.Save;
using ToaGame.Settings.Validation;
using ToaGame.Settings.Graphics;
using ToaGame.Settings.Controls;
using ToaGame.Settings.Integration.Audio;
using ToaGame.Settings.Integration.Localization;
namespace ToaGame.Settings.Tests;

public static class SettingsTests {
 public static void Run() { UnknownSetting(); ChangeAndReset(); Persistence(); Defaults(); Validation(); ResolutionValidation(); CorruptFileRecovery(); ControlsValidation(); Confirmation(); SaveIsolation(); StateValidation(); AllDefinitions(); GraphicsAdapter(); ControlsAdapter(); AudioAdapter(); LocalizationAdapter(); }
 static SettingsManager New(out string path) { path=Path.Combine(Path.GetTempPath(),"toa-settings-"+Guid.NewGuid()+".json"); return new SettingsManager(store:new JsonSettingsStore(path)); }
 static void UnknownSetting(){var m=New(out var p);try{if(m.TrySet("missing",1))throw new Exception("Unknown setting accepted.");}finally{Delete(p);}}
 static void ChangeAndReset(){var m=New(out var p);try{if(!m.TrySet("graphics.fps_limit",120))throw new Exception("FPS change failed.");m.Reset("graphics.fps_limit");if(m.State["graphics.fps_limit"].As<int>()!=60)throw new Exception("Reset failed.");if(!File.Exists(p))throw new Exception("Reset was not persisted.");}finally{Delete(p);}}
 static void Persistence(){var m=New(out var p);try{if(!m.TrySet("language.current","UZ"))throw new Exception("Language change failed.");var r=new SettingsManager(store:new JsonSettingsStore(p));if(r.State["language.current"].As<string>()!="UZ")throw new Exception("Load failed.");}finally{Delete(p);}}
 static void Defaults(){var m=New(out var p);try{m.TrySet("audio.music",.2f);m.ResetDefaults();if(Math.Abs(m.State["audio.music"].As<float>()-1f)>.0001)throw new Exception("Defaults failed.");}finally{Delete(p);}}
 static void Validation(){var v=new SettingsValidator();var e=v.ValidateDefinitions(new[]{new SettingDefinition("x","x",SettingType.Bool,true),new SettingDefinition("x","x",SettingType.Bool,true)});if(e.Count==0)throw new Exception("Duplicate not detected.");}
 static void ResolutionValidation(){var m=New(out var p);try{if(m.TrySet("graphics.resolution","bad",true))throw new Exception("Invalid resolution accepted.");if(!m.TrySet("graphics.resolution","2560x1440",true))throw new Exception("Valid resolution rejected.");if(m.TrySet("graphics.resolution","99999x99999",true))throw new Exception("Out-of-range resolution accepted.");}finally{Delete(p);}}
 static void CorruptFileRecovery(){var p=Path.Combine(Path.GetTempPath(),"toa-corrupt-"+Guid.NewGuid()+".json");File.WriteAllText(p,"{broken");try{var m=new SettingsManager(store:new JsonSettingsStore(p));if(m.State.Values.Count==0)throw new Exception("Defaults not recovered.");if(File.Exists(p))throw new Exception("Corrupt file was not moved aside.");}finally{Delete(p);}}
 static void ControlsValidation(){var m=New(out var p);try{if(!m.TrySet("controls.jump","KeyboardMouse:Space"))throw new Exception("Valid binding rejected.");if(m.TrySet("controls.jump","InvalidBinding"))throw new Exception("Invalid binding accepted.");}finally{Delete(p);}}
 static void Confirmation(){var m=New(out var p);try{if(m.TrySet("graphics.fullscreen",false))throw new Exception("Unconfirmed fullscreen change accepted.");if(!m.TrySet("graphics.fullscreen",false,true))throw new Exception("Confirmed fullscreen change failed.");}finally{Delete(p);}}
 static void SaveIsolation(){var section=new FakeSaveSection();var store=new GameSaveSettingsStore(section);var m=new SettingsManager(store:store);m.TrySet("language.current","EN");section.GameData="KEEP";store.Clear();if(section.GameData!="KEEP")throw new Exception("Clearing settings touched game data.");if(section.Settings.Values.Count!=0)throw new Exception("Settings were not cleared.");}

 static void AllDefinitions(){var ids=DefaultSettings.All.Select(x=>x.Id).ToList();if(ids.Count!=43)throw new Exception($"Expected 43 default settings, got {ids.Count}.");if(ids.Count!=ids.Distinct(StringComparer.Ordinal).Count())throw new Exception("Default setting IDs are not unique.");var v=new SettingsValidator();if(v.ValidateDefinitions(DefaultSettings.All).Count!=0)throw new Exception("Default definitions are invalid.");}
 static void GraphicsAdapter(){var runtime=new FakeGraphics();var m=New(out var p);try{var adapter=new GraphicsRuntimeAdapter(runtime);adapter.Apply(m.State);if(runtime.Settings is null||runtime.Settings.Resolution!="1920x1080"||runtime.Settings.FpsLimit!=60)throw new Exception("Graphics adapter failed.");}finally{Delete(p);}}
 static void ControlsAdapter(){var runtime=new FakeControls();var m=New(out var p);try{new ControlsRuntimeAdapter(runtime).Apply(m.State);if(!runtime.Bindings.ContainsKey("Jump")||runtime.Bindings["Jump"].Binding!="Space")throw new Exception("Controls adapter failed.");}finally{Delete(p);}}
 static void AudioAdapter(){var runtime=new FakeAudio();var m=New(out var p);try{new ExistingAudioRuntimeAdapter(runtime).Apply(m.State);if(runtime.Settings is null||runtime.Settings.MasterVolume!=1f||runtime.Settings.Mute)throw new Exception("Audio adapter failed.");}finally{Delete(p);}}
 static void LocalizationAdapter(){var runtime=new FakeLocalization();var m=New(out var p);try{new LocalizationSettingsAdapter(runtime).Apply(m.State);if(runtime.CurrentLanguage!="RU")throw new Exception("Localization adapter failed.");}finally{Delete(p);}}
 static void StateValidation(){var m=New(out var p);try{if(m.ValidateState().Count!=0)throw new Exception("Default state is invalid.");}finally{Delete(p);}}
 static void Delete(string path){try{if(File.Exists(path))File.Delete(path);foreach(var f in Directory.GetFiles(Path.GetDirectoryName(path)??"",Path.GetFileName(path)+".corrupt-*"))File.Delete(f);}catch{}}
 private sealed class FakeGraphics : IGraphicsRuntime { public GraphicsSettings? Settings; public void Apply(GraphicsSettings settings)=>Settings=settings; }
 private sealed class FakeControls : IControlsSettingsBridge { public IReadOnlyDictionary<string,ControlBinding> Bindings=new Dictionary<string,ControlBinding>(); public void Apply(IReadOnlyDictionary<string,ControlBinding> bindings)=>Bindings=bindings; }
 private sealed class FakeAudio : IExistingAudioRuntime { public AudioSettingsValues? Settings; public void Apply(AudioSettingsValues settings)=>Settings=settings; }
 private sealed class FakeLocalization : ILocalizationRuntime { public string CurrentLanguage {get;private set;}=""; public void SetLanguage(string language)=>CurrentLanguage=language; }
 private sealed class FakeSaveSection : IGameSaveSettingsSection { public string GameData="GAME"; public SettingsState Settings {get;private set;}=new(); public SettingsState LoadSettings()=>Settings.Clone(); public void SaveSettings(SettingsState state)=>Settings=state.Clone(); public void ClearSettings()=>Settings=new(); }
}
