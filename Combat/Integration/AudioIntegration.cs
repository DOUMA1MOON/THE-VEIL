using Game.Combat.Interfaces;

namespace Game.Combat.Integration;

public sealed class AudioIntegration
{
    private readonly ICombatAudioProvider? _provider;
    public AudioIntegration(ICombatAudioProvider? provider = null) => _provider = provider;
    public void Play(string eventId, string sourceId, string? targetId = null) => _provider?.Play(eventId, sourceId, targetId);
}
