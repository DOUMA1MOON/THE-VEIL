using ToaGame.Audio.Interfaces;

namespace ToaGame.Audio.Core;
public sealed class AudioEventBus : IAudioEventBus
{
    private readonly Dictionary<Type,List<Delegate>> _handlers=new();
    private readonly object _gate=new();
    public void Publish<T>(T evt){ Delegate[] copy; lock(_gate) copy=_handlers.TryGetValue(typeof(T),out var h)?h.ToArray():Array.Empty<Delegate>(); foreach(var d in copy) ((Action<T>)d)(evt); }
    public IDisposable Subscribe<T>(Action<T> handler){ lock(_gate){if(!_handlers.TryGetValue(typeof(T),out var h)) _handlers[typeof(T)]=h=new(); h.Add(handler);} return new Subscription(()=>{lock(_gate){if(_handlers.TryGetValue(typeof(T),out var h))h.Remove(handler);}}); }
    private sealed class Subscription:IDisposable{private Action? _dispose; public Subscription(Action d)=>_dispose=d; public void Dispose()=>Interlocked.Exchange(ref _dispose,null)?.Invoke();}
}
