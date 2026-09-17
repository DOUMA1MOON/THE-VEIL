using ToaGame.Audio.Core;
using ToaGame.Audio.Definitions;
using ToaGame.Audio.Events;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Environment;
public sealed class EnvironmentAudioSystem : IAmbientAudioProvider
{
    private readonly IAudioEventBus _events; private readonly Func<AmbientContext,AudioDefinition?> _resolve; private readonly Func<AudioDefinition,AudioPlayRequest,IAudioHandle> _play; private readonly IReverbProcessor? _reverb;
    private IAudioHandle? _ambientHandle; private AmbientContext? _context;
    public EnvironmentAudioSystem(IAudioEventBus events,IAudioAmbientResolver resolver,Func<AudioDefinition,AudioPlayRequest,IAudioHandle> play,IReverbProcessor? reverb=null) : this(events,ctx=>resolver.TryResolve(ctx,out var d)?d:null,play,reverb){}
    public EnvironmentAudioSystem(IAudioEventBus events,Func<AmbientContext,AudioDefinition?> resolver,Func<AudioDefinition,AudioPlayRequest,IAudioHandle> play,IReverbProcessor? reverb=null){_events=events;_resolve=resolver??throw new ArgumentNullException(nameof(resolver));_play=play??throw new ArgumentNullException(nameof(play));_reverb=reverb;}
    public void SetContext(AmbientContext context){
        var previous=_context; _context=context;
        if(previous is not null && previous.Equals(context))return;
        _ambientHandle?.Stop(.75f); _ambientHandle=null;
        var def=_resolve(context);
        if(def!=null)_ambientHandle=_play(def,new AudioPlayRequest(VolumeMultiplier:Math.Clamp(.65f+.35f*context.WeatherIntensity,0f,1f)));
        _reverb?.SetEnvironment(context.IsInterior?"interior":context.EnvironmentId,.75f);
        _events.Publish(new AmbientChanged(previous?.EnvironmentId,context.EnvironmentId));
    }
}
