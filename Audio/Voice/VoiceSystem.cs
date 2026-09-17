using ToaGame.Audio.Core;
using ToaGame.Audio.Definitions;
using ToaGame.Audio.Events;
using ToaGame.Audio.Interfaces;
using ToaGame.Audio.Localization;
namespace ToaGame.Audio.Voice;
public sealed class VoiceSystem : IVoicePlayer
{
    private readonly Func<AudioDefinition,AudioPlayRequest,IAudioHandle> _play; private readonly IAudioEventBus _events; private readonly IAudioLocalizationResolver _localization;
    public VoiceSystem(Func<AudioDefinition,AudioPlayRequest,IAudioHandle> play,IAudioEventBus events,IAudioLocalizationResolver localization){_play=play;_events=events;_localization=localization;}
    public IAudioHandle PlayVoice(VoiceDefinition definition,VoicePlayRequest request){
        if(!_localization.TryResolveVoice(definition.LocalizedAssets,request.Language,out var asset)){
            if(request.AllowSubtitleFallback&&!string.IsNullOrWhiteSpace(definition.LocalizationKey))_events.Publish(new SubtitleFallbackRequested(definition.LocalizationKey!,request.Language,request.Owner));
            return NullHandle.Instance;
        }
        var d=new AudioDefinition(definition.Id,definition.BusId,new[]{asset},definition.Volume,1f,false,request.Transform.HasValue?AudioSpace.ThreeD:AudioSpace.TwoD,definition.Priority);
        var h=_play(d,new AudioPlayRequest(request.Transform,1f,1f,request.PriorityOverride,request.Owner));
        _events.Publish(new VoiceStarted(definition.Id,definition.CharacterId,definition.State));
        if(definition.BusId.Equals("Nexus",StringComparison.OrdinalIgnoreCase))_events.Publish(new NexusVoiceStarted(definition.Id,definition.State));
        if(h is IAudioCompletionHandle completed) completed.Completed += ()=>_events.Publish(new VoiceFinished(definition.Id,definition.CharacterId));
        return h;
    }
    public void StopVoice(IAudioHandle handle,float fadeSeconds=.15f)=>handle.Stop(fadeSeconds);
    private sealed class NullHandle:IAudioHandle{public static readonly NullHandle Instance=new();public bool IsPlaying=>false;public void Stop(float fadeSeconds=0f){}}
}
