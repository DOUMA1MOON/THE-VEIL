using ToaGame.Settings.Core;
using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Integration.Audio;

public sealed record AudioSettingsValues(float MasterVolume,float MusicVolume,float SfxVolume,float DialogueVolume,float AmbientVolume,float UiVolume,bool Mute);
public interface IExistingAudioRuntime { void Apply(AudioSettingsValues settings); }

public sealed class ExistingAudioRuntimeAdapter : ISettingApplier {
 private readonly IExistingAudioRuntime _audio;
 public ExistingAudioRuntimeAdapter(IExistingAudioRuntime audio) => _audio = audio;
 public void Apply(SettingsState s) {
  float Get(string id) => s.TryGet(id,out var v) ? Math.Clamp(v.As<float>(),0f,1f) : 1f;
  var mute=s.TryGet("audio.mute",out var m) && m.As<bool>();
  _audio.Apply(new AudioSettingsValues(Get("audio.master_volume"),Get("audio.music"),Get("audio.sfx"),Get("audio.dialogue"),Get("audio.ambient"),Get("audio.ui"),mute));
 }
}
