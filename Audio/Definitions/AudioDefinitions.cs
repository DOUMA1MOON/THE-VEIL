using ToaGame.Audio.Core;

namespace ToaGame.Audio.Definitions;

public sealed record AudioDefinition(
    AudioId Id,
    string Category,
    IReadOnlyList<string> Clips,
    float Volume = 1f,
    float Pitch = 1f,
    bool Loop = false,
    AudioSpace Space = AudioSpace.TwoD,
    AudioPriority Priority = AudioPriority.Normal,
    int MaxInstances = 8,
    Attenuation? Attenuation = null,
    string? LocalizationKey = null,
    IReadOnlyCollection<string>? Tags = null);

public sealed record VoiceDefinition(
    AudioId Id,
    string CharacterId,
    string? LocalizationKey,
    IReadOnlyDictionary<string,string> LocalizedAssets,
    float Volume = 1f,
    AudioPriority Priority = AudioPriority.High,
    VoiceState State = VoiceState.Normal,
    string BusId = "Dialogue");

public readonly record struct AudioPlayRequest(
    AudioTransform? Transform = null,
    float VolumeMultiplier = 1f,
    float PitchMultiplier = 1f,
    AudioPriority? PriorityOverride = null,
    EntityId? Owner = null,
    string? SurfaceTag = null,
    string? RegionTag = null);

public readonly record struct VoicePlayRequest(
    string Language,
    AudioTransform? Transform = null,
    EntityId? Owner = null,
    bool AllowSubtitleFallback = true,
    AudioPriority? PriorityOverride = null);

public sealed record AudioZoneDefinition(
    string Id,
    IReadOnlyCollection<string> Tags,
    string? AmbienceId = null,
    string? MusicState = null,
    string? ReverbEnvironment = null,
    float VoiceProcessing = 0f,
    AudioPriority Priority = AudioPriority.Normal);

public sealed record AmbientContext(
    string? RegionId,
    string? LocationId,
    string? EnvironmentId,
    bool IsInterior,
    WeatherState Weather,
    float WeatherIntensity,
    float WindStrength,
    DayPhase DayPhase,
    IReadOnlyCollection<string> Tags);

public sealed record AudioAsset(string Key, object NativeAsset);

public static class AudioDefinitionValidator
{
    public static void Validate(AudioDefinition d)
    {
        if(string.IsNullOrWhiteSpace(d.Id.Value)) throw new ArgumentException("AudioDefinition.Id is required.");
        if(string.IsNullOrWhiteSpace(d.Category)) throw new ArgumentException($"AudioDefinition '{d.Id}' category is required.");
        if(d.Clips is null || d.Clips.Count==0 || d.Clips.All(string.IsNullOrWhiteSpace)) throw new ArgumentException($"AudioDefinition '{d.Id}' must contain at least one clip.");
        if(!MathEx.IsFinite(d.Volume) || d.Volume<0f) throw new ArgumentOutOfRangeException(nameof(d.Volume));
        if(!MathEx.IsFinite(d.Pitch) || d.Pitch<=0f) throw new ArgumentOutOfRangeException(nameof(d.Pitch));
        if(d.MaxInstances<1) throw new ArgumentOutOfRangeException(nameof(d.MaxInstances));
        if(d.Attenuation is { } a && (a.MinDistance<0f || a.MaxDistance<=a.MinDistance || a.Rolloff<=0f)) throw new ArgumentException($"Invalid attenuation for '{d.Id}'.");
    }
}
