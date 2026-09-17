using ToaGame.Audio.Definitions;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Streaming;

public sealed class NoOpAudioStreamer : IAssetStreamer
{
    public ValueTask<AudioAsset?> LoadAsync(string assetKey,CancellationToken cancellationToken=default)=>ValueTask.FromResult<AudioAsset?>(null);
    public void Release(string assetKey){}
}

/// Small reference-counted cache around an engine-specific streamer. It keeps the core engine-agnostic.
public sealed class CachedAudioStreamer : IAssetStreamer
{
    private sealed record Entry(AudioAsset Asset,int References);
    private readonly IAssetStreamer _inner; private readonly Dictionary<string,Entry> _cache=new(StringComparer.Ordinal); private readonly object _gate=new();
    public CachedAudioStreamer(IAssetStreamer inner)=>_inner=inner??throw new ArgumentNullException(nameof(inner));
    public async ValueTask<AudioAsset?> LoadAsync(string assetKey,CancellationToken cancellationToken=default)
    {
        if(string.IsNullOrWhiteSpace(assetKey)) throw new ArgumentException("Asset key is required.",nameof(assetKey));
        lock(_gate) if(_cache.TryGetValue(assetKey,out var e)){_cache[assetKey]=e with {References=e.References+1};return e.Asset;}
        var asset=await _inner.LoadAsync(assetKey,cancellationToken).ConfigureAwait(false);
        if(asset is null)return null;
        lock(_gate){if(_cache.TryGetValue(assetKey,out var existing)){_cache[assetKey]=existing with {References=existing.References+1};return existing.Asset;} _cache[assetKey]=new Entry(asset,1);return asset;}
    }
    public void Release(string assetKey)
    {
        if(string.IsNullOrWhiteSpace(assetKey))return;
        Entry? release=null;
        lock(_gate) if(_cache.TryGetValue(assetKey,out var e)){if(e.References<=1){_cache.Remove(assetKey);release=e;}else _cache[assetKey]=e with {References=e.References-1};}
        if(release is not null)_inner.Release(assetKey);
    }
}
