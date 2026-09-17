namespace GameHost.Audio;

public enum AudioAssetKind { Music, Sfx, Voice }
public sealed record AudioAsset(string Id, AudioAssetKind Kind, string RelativePath, string LocalizationKey = "");

public interface IAudioAssetRegistry
{
    IReadOnlyCollection<AudioAsset> Assets { get; }
    void Register(AudioAsset asset);
    bool TryGet(string id, out AudioAsset? asset);
}

public sealed class AudioAssetRegistry : IAudioAssetRegistry
{
    private readonly Dictionary<string, AudioAsset> _assets = new(StringComparer.Ordinal);
    public IReadOnlyCollection<AudioAsset> Assets => _assets.Values.ToArray();
    public void Register(AudioAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        if (string.IsNullOrWhiteSpace(asset.Id) || string.IsNullOrWhiteSpace(asset.RelativePath)) throw new ArgumentException("Audio asset requires Id and RelativePath.", nameof(asset));
        _assets[asset.Id] = asset;
    }
    public bool TryGet(string id, out AudioAsset? asset) => _assets.TryGetValue(id, out asset);
}
