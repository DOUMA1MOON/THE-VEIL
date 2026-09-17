using ToaGame.Audio.Core;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Integration.Quests;
public interface IQuestsAudioEvents { IDisposable Subscribe(Action<AudioSignal> handler); }
public readonly record struct AudioSignal(string EventId,EntityId? Source,AudioTransform? Transform,string? Tag=null);
public sealed class QuestsAudioAdapter:IAudioIntegrationAdapter
{
 private readonly IQuestsAudioEvents _source; public QuestsAudioAdapter(IQuestsAudioEvents source)=>_source=source;
 public IDisposable Connect(AudioRuntime runtime)=>_source.Subscribe(e=>runtime.Events.Publish(new AudioEventForwarded(e.EventId,e.Source,e.Transform,e.Tag)));
}
public readonly record struct AudioEventForwarded(string EventId,EntityId? Source,AudioTransform? Transform,string? Tag);
