using ToaGame.Audio.Core;
using ToaGame.Audio.Events;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Integration.Nexus;
public interface INexusAudioEvents { IDisposable Subscribe(Action<NexusAudioSignal> handler); }
public readonly record struct NexusAudioSignal(string EventId,EntityId? Source,bool IsThreat,VoiceState State);
public sealed class NexusAudioAdapter:IAudioIntegrationAdapter
{
 private readonly INexusAudioEvents _source; public NexusAudioAdapter(INexusAudioEvents source)=>_source=source;
 public IDisposable Connect(AudioRuntime runtime)=>_source.Subscribe(e=>{
     runtime.Events.Publish(new NexusVoiceStateChanged(e.State,e.Source));
     if(e.IsThreat) runtime.Events.Publish(new NexusProtectionAudioTriggered(e.EventId,e.Source));
 });
}
