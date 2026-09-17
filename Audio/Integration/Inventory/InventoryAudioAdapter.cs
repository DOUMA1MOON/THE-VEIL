using ToaGame.Audio.Core;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Integration.Inventory;
public interface IInventoryAudioEvents { IDisposable Subscribe(Action<AudioSignal> handler); }
public readonly record struct AudioSignal(string EventId,EntityId? Source,AudioTransform? Transform,string? Tag=null);
public sealed class InventoryAudioAdapter:IAudioIntegrationAdapter
{
 private readonly IInventoryAudioEvents _source; public InventoryAudioAdapter(IInventoryAudioEvents source)=>_source=source;
 public IDisposable Connect(AudioRuntime runtime)=>_source.Subscribe(e=>runtime.Events.Publish(new AudioEventForwarded(e.EventId,e.Source,e.Transform,e.Tag)));
}
public readonly record struct AudioEventForwarded(string EventId,EntityId? Source,AudioTransform? Transform,string? Tag);
