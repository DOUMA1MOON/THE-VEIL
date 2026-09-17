using ToaGame.Audio.Core;
using ToaGame.Audio.Definitions;
using ToaGame.Audio.Interfaces;

namespace ToaGame.Audio.Environment;

/// Resolves the active audio zone from externally supplied zone memberships.
/// The world owns spatial membership; Audio only consumes the resulting set.
public sealed class AudioZoneManager
{
    private readonly AudioRuntime _runtime;
    private readonly IReverbProcessor? _reverb;
    private readonly Dictionary<string,AudioZoneDefinition> _zones = new(StringComparer.Ordinal);
    private IAudioHandle? _ambience;
    private string? _activeId;
    private MusicState _musicBeforeZone = MusicState.Silence;
    private bool _zoneOwnsMusic;

    public AudioZoneManager(AudioRuntime runtime, IReverbProcessor? reverb = null)
    { _runtime=runtime; _reverb=reverb; }

    public void Register(AudioZoneDefinition zone)
    {
        if(string.IsNullOrWhiteSpace(zone.Id)) throw new ArgumentException("Zone id is required.",nameof(zone));
        if(zone.Tags is null) throw new ArgumentNullException(nameof(zone.Tags));
        if(!MathEx.IsFinite(zone.VoiceProcessing)||zone.VoiceProcessing<0f) throw new ArgumentOutOfRangeException(nameof(zone.VoiceProcessing));
        _zones[zone.Id]=zone;
    }

    public void Unregister(string id)
    {
        if(string.IsNullOrWhiteSpace(id)) return;
        _zones.Remove(id);
        if(StringComparer.Ordinal.Equals(_activeId,id)) Apply(null);
    }

    public void SetActive(IEnumerable<string> zoneIds)
    {
        var active=_zones.Values
            .Where(z=>zoneIds.Contains(z.Id,StringComparer.Ordinal))
            .OrderByDescending(z=>(int)z.Priority)
            .ThenBy(z=>z.Id,StringComparer.Ordinal)
            .FirstOrDefault();
        Apply(active);
    }

    private void Apply(AudioZoneDefinition? zone)
    {
        if(zone?.Id==_activeId) return;
        _ambience?.Stop(.5f); _ambience=null;
        if(_zoneOwnsMusic){_runtime.Music.SetState(_musicBeforeZone,.75f);_zoneOwnsMusic=false;}
        _activeId=zone?.Id;
        if(zone is null){_reverb?.SetEnvironment(null,.5f);return;}
        if(!string.IsNullOrWhiteSpace(zone.AmbienceId) && _runtime.Definitions.TryGet(new AudioId(zone.AmbienceId!),out var definition))
            _ambience=_runtime.Play(definition,new AudioPlayRequest());
        _reverb?.SetEnvironment(zone.ReverbEnvironment,.5f);
        if(Enum.TryParse<MusicState>(zone.MusicState,true,out var music)){_musicBeforeZone=_runtime.Music.Current;_runtime.Music.SetState(music,.75f);_zoneOwnsMusic=true;}
    }
}
