using ToaGame.Audio.Core;
using ToaGame.Audio.Definitions;
using ToaGame.Audio.Settings;

namespace ToaGame.Audio.Interfaces;

public interface IAudioPlayer
{
    IAudioHandle Play(AudioDefinition definition, AudioPlayRequest request);
    void Stop(IAudioHandle handle, float fadeSeconds = 0f);
}
public interface IAudioHandle { bool IsPlaying { get; } void Stop(float fadeSeconds = 0f); }
public interface IAudioCompletionHandle : IAudioHandle { event Action? Completed; }
public interface IAudioFadableHandle : IAudioHandle { void FadeTo(float volume, float fadeSeconds); }
public interface IAudioMusicResolver { bool TryResolve(MusicState state, out AudioDefinition definition); }
public interface IAudioAmbientResolver { bool TryResolve(AmbientContext context, out AudioDefinition definition); }
public interface IAudioSource { AudioTransform Transform { get; set; } }
public interface IAudioListener { AudioTransform Transform { get; } }
public interface IAudioBus { string Id { get; } float Volume { get; set; } bool Muted { get; set; } bool Enabled { get; set; } }
public interface IMusicPlayer { MusicState Current { get; } void SetState(MusicState state, float transitionSeconds = 1.5f); void Stop(float fadeSeconds = 1.5f); }
public interface IVoicePlayer { IAudioHandle PlayVoice(VoiceDefinition definition, VoicePlayRequest request); void StopVoice(IAudioHandle handle, float fadeSeconds = .15f); }
public interface IAmbientAudioProvider { void SetContext(AmbientContext context); }
public interface IAudioDefinitionRepository { bool TryGet(AudioId id, out AudioDefinition definition); bool TryGetVoice(AudioId id, out VoiceDefinition definition); }
public interface IAudioEventBus { void Publish<T>(T evt); IDisposable Subscribe<T>(Action<T> handler); }
public interface IAudioSettingsStore { AudioSettingsData Load(); void Save(AudioSettingsData data); }
public interface IAudioClock { double TimeSeconds { get; } }
public interface IWorldAudioContext { string? RegionId { get; } string? LocationId { get; } string? EnvironmentId { get; } bool IsInterior { get; } }
public interface IWeatherAudioContext { WeatherState State { get; } float Intensity { get; } float WindStrength { get; } }
public interface IDayNightAudioContext { DayPhase Phase { get; } float NormalizedTime { get; } }
public interface IReverbProcessor { void SetEnvironment(string? environmentId, float blendSeconds); }
public interface IAssetStreamer { ValueTask<AudioAsset?> LoadAsync(string assetKey, CancellationToken cancellationToken = default); void Release(string assetKey); }
public interface IAudioPool { IAudioHandle Rent(); void Return(IAudioHandle handle); }
public interface IAudioIntegrationAdapter { IDisposable Connect(AudioRuntime runtime); }
