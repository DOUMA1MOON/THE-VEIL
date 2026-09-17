using ToaGame.Audio.Buses;
using ToaGame.Audio.Definitions;
using ToaGame.Audio.Events;
using ToaGame.Audio.Interfaces;
using ToaGame.Audio.Localization;
using ToaGame.Audio.Music;
using ToaGame.Audio.Settings;
using ToaGame.Audio.Voice;

namespace ToaGame.Audio.Core;
public sealed class AudioRuntime : AudioSettings.ISettingsSink, IDisposable
{
    public AudioBusGraph Buses { get; } = new();
    public IAudioPlayer Player { get; }
    public IAudioEventBus Events { get; }
    public IMusicPlayer Music { get; }
    public IVoicePlayer Voice { get; }
    public AudioSettingsController Settings { get; }
    public IAudioDefinitionRepository Definitions { get; }
    private readonly IAudioSettingsStore _store;
    private readonly Dictionary<AudioId,List<ActiveEntry>> _active=new();
    private readonly object _gate=new();
    private long _sequence;
    private readonly List<IDisposable> _connections = new();
    public AudioRuntime(IAudioPlayer player, IAudioSettingsStore store, IAudioDefinitionRepository definitions, IAudioLocalizationResolver? localization = null)
    {
        Player = player; _store = store; Definitions = definitions; Events = new AudioEventBus();
        Music = new MusicSystem(Events, (definition, request) => Play(definition, request));
        ((MusicSystem)Music).SetResolver(new RepositoryMusicResolver(definitions));
        var loc = localization ?? new AudioLocalizationResolver();
        Voice = new VoiceSystem((definition, request) => Play(definition, request), Events, loc);
        var loaded = Normalize(store.Load()); Settings = new AudioSettingsController(loaded, this); Apply(loaded);
    }
    public IAudioHandle Play(AudioId id, AudioPlayRequest request)
    {
        Events.Publish(new AudioPlayRequested(id, request));
        return Definitions.TryGet(id, out var definition) ? Play(definition, request) : new SilentHandle();
    }
    public IAudioHandle Play(AudioDefinition definition, AudioPlayRequest request)
    {
        AudioDefinitionValidator.Validate(definition);
        if(!Buses.Buses.TryGetValue(definition.Category,out var bus)) bus=Buses.Get(AudioBusIds.SFX);
        var busGain = Buses.EffectiveGain(definition.Category);
        if (busGain <= 0f || !bus.Enabled) return new SilentHandle();
        lock(_gate){
            if(!_active.TryGetValue(definition.Id,out var list)){list=new List<ActiveEntry>();_active[definition.Id]=list;}
            list.RemoveAll(e=>!e.Handle.IsPlaying);
            var max=Math.Max(1,definition.MaxInstances);
            if(list.Count>=max){
                var incoming=request.PriorityOverride??definition.Priority;
                var victim=list.OrderBy(e=>(int)e.Priority).ThenBy(e=>e.Sequence).First();
                if((int)incoming < (int)victim.Priority) return new SilentHandle();
                victim.Handle.Stop(.05f);
                list.Remove(victim);
            }
            var handle=Player.Play(definition, request with { VolumeMultiplier = request.VolumeMultiplier * busGain });
            TrackedHandle? tracked=null;
            tracked=new TrackedHandle(handle,()=>{Untrack(definition.Id,tracked!);Events.Publish(new AudioStopped(definition.Id,request.Owner));},()=>{Untrack(definition.Id,tracked!);Events.Publish(new AudioCompleted(definition.Id,request.Owner));});
            list.Add(new ActiveEntry(tracked,request.PriorityOverride??definition.Priority,++_sequence));
            return tracked;
        }
    }
    private void Untrack(AudioId id,IAudioHandle handle){lock(_gate) if(_active.TryGetValue(id,out var list)){list.RemoveAll(e=>ReferenceEquals(e.Handle,handle));if(list.Count==0)_active.Remove(id);}}
    public void Apply(AudioSettingsData data)
    {
        data = Normalize(data);
        Set(AudioBusIds.Master, data.MasterVolume, true, false);
        Set(AudioBusIds.Music, data.MusicVolume, data.MusicEnabled, false);
        Set(AudioBusIds.SFX, data.SfxVolume, data.SfxEnabled, false);
        Set(AudioBusIds.Dialogue, data.DialogueVolume, data.DialogueEnabled, false);
        Set(AudioBusIds.Ambient, data.AmbientVolume, data.AmbientEnabled, false);
        Set(AudioBusIds.UI, data.UiVolume, data.UiEnabled, false);
    }
    public void Save(AudioSettingsData data) => _store.Save(Normalize(data));
    public IDisposable Connect(IAudioIntegrationAdapter adapter) { if(adapter is null) throw new ArgumentNullException(nameof(adapter)); var connection=adapter.Connect(this); lock(_gate) _connections.Add(connection); return new OwnedConnection(connection,_connections,_gate); }
    public void Dispose(){ IDisposable[] items; lock(_gate){items=_connections.ToArray();_connections.Clear();} foreach(var item in items)item.Dispose(); }
    private static AudioSettingsData Normalize(AudioSettingsData d) => d with
    {
        SchemaVersion = Math.Max(1, d.SchemaVersion), MasterVolume = Clamp(d.MasterVolume), MusicVolume = Clamp(d.MusicVolume),
        SfxVolume = Clamp(d.SfxVolume), DialogueVolume = Clamp(d.DialogueVolume), AmbientVolume = Clamp(d.AmbientVolume), UiVolume = Clamp(d.UiVolume)
    };
    private static float Clamp(float v) => Math.Clamp(MathEx.IsFinite(v) ? v : 1f, 0f, 1f);
    private void Set(string id, float volume, bool enabled, bool mute) { var b = Buses.Get(id); b.Volume = volume; b.Enabled = enabled; b.Muted = mute; }
    private sealed class RepositoryMusicResolver : IAudioMusicResolver { private readonly IAudioDefinitionRepository _repo; public RepositoryMusicResolver(IAudioDefinitionRepository repo)=>_repo=repo; public bool TryResolve(MusicState state,out AudioDefinition definition)=>_repo.TryGet(new AudioId($"music.{state}"),out definition!); }
    private sealed record ActiveEntry(IAudioHandle Handle,AudioPriority Priority,long Sequence);
    private sealed class SilentHandle : IAudioHandle { public bool IsPlaying=>false; public void Stop(float fadeSeconds=0f){} }
    private sealed class TrackedHandle:IAudioHandle,IAudioCompletionHandle,IAudioFadableHandle{private readonly IAudioHandle _inner;private readonly Action _onStop;private readonly Action _onCompleted;private int _ended;public event Action? Completed;public TrackedHandle(IAudioHandle inner,Action onStop,Action onCompleted){_inner=inner;_onStop=onStop;_onCompleted=onCompleted;if(inner is IAudioCompletionHandle c)c.Completed+=Complete;}public bool IsPlaying=>_inner.IsPlaying;public void Stop(float fadeSeconds=0f){if(Interlocked.Exchange(ref _ended,1)==0){_inner.Stop(fadeSeconds);_onStop();}}public void FadeTo(float volume,float fadeSeconds){if(_inner is IAudioFadableHandle f)f.FadeTo(volume,fadeSeconds);}private void Complete(){if(Interlocked.Exchange(ref _ended,1)==0){_onCompleted();Completed?.Invoke();}}}
    private sealed class OwnedConnection:IDisposable{private IDisposable? _inner;private readonly List<IDisposable> _owner;private readonly object _gate;public OwnedConnection(IDisposable inner,List<IDisposable> owner,object gate){_inner=inner;_owner=owner;_gate=gate;}public void Dispose(){var x=Interlocked.Exchange(ref _inner,null);if(x is null)return;lock(_gate)_owner.Remove(x);x.Dispose();}}
}
