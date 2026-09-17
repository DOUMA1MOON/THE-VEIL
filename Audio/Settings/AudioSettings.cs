namespace ToaGame.Audio.Settings;

public sealed record AudioSettingsData(
    int SchemaVersion=1,
    float MasterVolume=1f,
    float MusicVolume=1f,
    float SfxVolume=1f,
    float DialogueVolume=1f,
    float AmbientVolume=1f,
    float UiVolume=1f,
    bool MusicEnabled=true,
    bool SfxEnabled=true,
    bool DialogueEnabled=true,
    bool AmbientEnabled=true,
    bool UiEnabled=true);

public sealed class AudioSettingsController
{
    public AudioSettingsData Current { get; private set; }
    private readonly AudioSettings.ISettingsSink _sink;
    public AudioSettingsController(AudioSettingsData initial, AudioSettings.ISettingsSink sink){Current=initial;_sink=sink;}
    public void Apply(AudioSettingsData data){Current=data with { SchemaVersion=Math.Max(1,data.SchemaVersion) }; _sink.Apply(Current);}
    public void Save()=>_sink.Save(Current);
}
public static class AudioSettings
{
    public interface ISettingsSink { void Apply(AudioSettingsData data); void Save(AudioSettingsData data); }
}
