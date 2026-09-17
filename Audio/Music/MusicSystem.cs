using ToaGame.Audio.Core;
using ToaGame.Audio.Definitions;
using ToaGame.Audio.Events;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Music;
public sealed class MusicSystem : IMusicPlayer
{
    private readonly IAudioEventBus _events; private readonly Func<AudioDefinition,AudioPlayRequest,IAudioHandle> _play;
    private readonly object _gate=new(); private IAudioHandle? _active;
    public MusicState Current { get; private set; }=MusicState.Silence;
    public MusicSystem(IAudioEventBus events,Func<AudioDefinition,AudioPlayRequest,IAudioHandle> play){_events=events;_play=play??throw new ArgumentNullException(nameof(play));}
    public void SetState(MusicState state,float transitionSeconds=1.5f){
        transitionSeconds=Math.Max(0f,transitionSeconds); IAudioHandle? oldHandle; MusicState old;
        lock(_gate){if(Current==state)return; old=Current; oldHandle=_active; _active=null; Current=state;}
        oldHandle?.Stop(transitionSeconds);
        _events.Publish(new MusicChanged(old,state));
        if(state==MusicState.Silence){_events.Publish(new MusicStopped(old));return;}
        // The repository is resolved by the runtime's normal AudioDefinition lookup via the resolver delegate below.
        var id=new AudioId($"music.{state}");
        var handle=TryPlay(id,state);
        if(handle is IAudioFadableHandle nextFadable) nextFadable.FadeTo(1f,transitionSeconds);
        lock(_gate){if(Current==state)_active=handle; else handle?.Stop(transitionSeconds);}
        if(handle!=null&&handle.IsPlaying)_events.Publish(new MusicStarted(state));
    }
    private IAudioHandle? TryPlay(AudioId id,MusicState state){
        // Music definitions are supplied through the optional resolver installed by SetResolver.
        if(_resolver is not null && _resolver.TryResolve(state, out var def)) return _play(def,new AudioPlayRequest());
        return null;
    }
    private IAudioMusicResolver? _resolver;
    public void SetResolver(IAudioMusicResolver resolver)=>_resolver=resolver??throw new ArgumentNullException(nameof(resolver));
    public void Stop(float fadeSeconds=1.5f)=>SetState(MusicState.Silence,fadeSeconds);
}
