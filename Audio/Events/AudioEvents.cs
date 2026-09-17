using ToaGame.Audio.Core;
using ToaGame.Audio.Definitions;

namespace ToaGame.Audio.Events;
public readonly record struct AudioPlayRequested(AudioId AudioId, AudioPlayRequest Request);
public readonly record struct AudioStopped(AudioId AudioId, EntityId? Owner);
public readonly record struct AudioCompleted(AudioId AudioId, EntityId? Owner);
public readonly record struct MusicChanged(MusicState Previous, MusicState Current);
public readonly record struct MusicStarted(MusicState State);
public readonly record struct MusicStopped(MusicState State);
public readonly record struct VoiceStarted(AudioId VoiceId, string CharacterId, VoiceState State);
public readonly record struct VoiceFinished(AudioId VoiceId, string CharacterId);
public readonly record struct AmbientChanged(string? PreviousEnvironment, string? CurrentEnvironment);
public readonly record struct CombatAudioTriggered(string EventId, EntityId? Source, AudioTransform? Transform);
public readonly record struct NexusVoiceStarted(AudioId VoiceId, VoiceState State);
public readonly record struct NexusProtectionAudioTriggered(string EventId, EntityId? Source);
public readonly record struct NexusVoiceStateChanged(VoiceState State, EntityId? Source);
public readonly record struct SubtitleFallbackRequested(string LocalizationKey, string Language, EntityId? Speaker);
