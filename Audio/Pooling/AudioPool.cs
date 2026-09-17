using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Pooling;
public sealed class AudioPool : IAudioPool
{
    private readonly Func<IAudioHandle> _factory; private readonly Stack<IAudioHandle> _pool=new(); private readonly int _capacity; private int _created;
    public AudioPool(Func<IAudioHandle> factory,int capacity=32){_factory=factory??throw new ArgumentNullException(nameof(factory));if(capacity<1)throw new ArgumentOutOfRangeException(nameof(capacity));_capacity=capacity;}
    public IAudioHandle Rent(){if(_pool.Count>0)return _pool.Pop();if(_created>=_capacity)return new RejectedHandle();_created++;return _factory();}
    public void Return(IAudioHandle handle){if(handle is null)return;if(_pool.Count<_capacity)_pool.Push(handle);else handle.Stop();}
    private sealed class RejectedHandle:IAudioHandle{public bool IsPlaying=>false;public void Stop(float fadeSeconds=0f){}}
}
