using ToaGame.Audio.Core;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Integration.Characters;
public interface ICharactersAudioEvents { IDisposable Subscribe(Action<AudioSignal> handler); }
public readonly record struct AudioSignal(string EventId,EntityId? Source,AudioTransform? Transform,string? Tag=null);
public sealed class CharactersAudioAdapter:IAudioIntegrationAdapter
{
 private readonly ICharactersAudioEvents _source; public CharactersAudioAdapter(ICharactersAudioEvents source)=>_source=source;
 public IDisposable Connect(AudioRuntime runtime)=>_source.Subscribe(e=>runtime.Events.Publish(new AudioEventForwarded(e.EventId,e.Source,e.Transform,e.Tag)));
}
public readonly record struct AudioEventForwarded(string EventId,EntityId? Source,AudioTransform? Transform,string? Tag);
