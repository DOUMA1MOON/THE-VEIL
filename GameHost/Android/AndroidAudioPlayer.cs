using global::Android.Content.Res;
using global::Android.Media;
using global::Android.Content;

namespace ToaGame.GameHost.Android;

internal sealed class AndroidAudioPlayer : IDisposable
{
    private readonly AssetManager _assets;
    private readonly List<MediaPlayer> _players = [];
    private readonly object _gate = new();
    private string _language = "ru";
    private readonly Context _context;

    public AndroidAudioPlayer(Context context, AssetManager assets)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _assets = assets ?? throw new ArgumentNullException(nameof(assets));
    }
    public void SetLanguage(string language) => _language = language is "ru" or "uz" or "en" ? language : "ru";

    public void Play(string assetPath, bool loop = false)
    {
        var prefs = _context.GetSharedPreferences("the_veil_settings_v1", FileCreationMode.Private);
        if (prefs?.GetBoolean("sound", true) != true) return;
        PlayAsset(assetPath, loop);
    }

    public void PlayLocalizedVoice(string cue)
    {
        var prefs = _context.GetSharedPreferences("the_veil_settings_v1", FileCreationMode.Private);
        if (prefs?.GetBoolean("voice", true) != true) return;
        var path = cue switch
        {
            "nexus" => $"Audio/Assets/voice_nexus_{_language}.wav",
            "toa_reveal" => $"Audio/Assets/voice_toa_reveal_{_language}.wav",
            _ => null
        };
        if (path is not null) PlayAsset(path);
    }

    private void PlayAsset(string assetPath, bool loop = false)
    {
        if (string.IsNullOrWhiteSpace(assetPath)) return;
        try
        {
            using var afd = _assets.OpenFd(assetPath);
            var player = new MediaPlayer();
            player.SetDataSource(afd.FileDescriptor, afd.StartOffset, afd.Length);
            player.Looping = loop;
            var prefs = _context.GetSharedPreferences("the_veil_settings_v1", FileCreationMode.Private);
            var volumeKey = assetPath.Contains("voice_", StringComparison.OrdinalIgnoreCase) ? "voice_volume" : assetPath.Contains("main_theme", StringComparison.OrdinalIgnoreCase) ? "music_volume" : "sfx_volume";
            var volume = Math.Clamp(prefs?.GetFloat(volumeKey, 1f) ?? 1f, 0f, 1f);
            player.SetVolume(volume, volume);
            player.Prepared += (_, _) => { try { player.Start(); } catch { Release(player); } };
            player.Completion += (_, _) => Release(player);
            player.Error += (_, _) => Release(player);
            lock (_gate) _players.Add(player);
            player.PrepareAsync();
        }
        catch { }
    }

    private void Release(MediaPlayer player)
    {
        try { player.Stop(); } catch { }
        try { player.Release(); } catch { }
        lock (_gate) _players.Remove(player);
    }

    public void Dispose()
    {
        MediaPlayer[] players;
        lock (_gate) { players = _players.ToArray(); _players.Clear(); }
        foreach (var player in players) { try { player.Stop(); } catch { } try { player.Release(); } catch { } }
    }
}
