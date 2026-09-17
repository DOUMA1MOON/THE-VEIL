using ToaGame.Audio.Core;
using ToaGame.Audio.Events;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Integration.Combat;
public interface ICombatAudioEvents { IDisposable Subscribe(Action<CombatAudioSignal> handler); }
public readonly record struct CombatAudioSignal(string EventId,EntityId? Source,AudioTransform? Transform);
public sealed class CombatAudioAdapter:IAudioIntegrationAdapter
{
    private readonly ICombatAudioEvents _source; public CombatAudioAdapter(ICombatAudioEvents source)=>_source=source;
    public IDisposable Connect(AudioRuntime runtime)=>_source.Subscribe(e=>runtime.Events.Publish(new CombatAudioTriggered(e.EventId,e.Source,e.Transform)));
}
