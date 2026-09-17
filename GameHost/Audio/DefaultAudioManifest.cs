namespace GameHost.Audio;

public static class DefaultAudioManifest
{
    public static void RegisterRequired(IAudioAssetRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.Register(new("music.main_theme", AudioAssetKind.Music, "Audio/Assets/main_theme.wav"));
        registry.Register(new("sfx.ui_click", AudioAssetKind.Sfx, "Audio/Assets/menu_chime.wav"));
        registry.Register(new("sfx.footstep", AudioAssetKind.Sfx, "Audio/Assets/footstep.wav"));
        registry.Register(new("sfx.attack", AudioAssetKind.Sfx, "Audio/Assets/attack.wav"));
        registry.Register(new("sfx.reload", AudioAssetKind.Sfx, "Audio/Assets/reload.wav"));
        foreach (var lang in new[]{"ru","uz","en"})
        {
            registry.Register(new($"voice.nexus.{lang}", AudioAssetKind.Voice, $"Audio/Assets/voice_nexus_{lang}.wav", "voice.nexus"));
            registry.Register(new($"voice.toa.reveal.{lang}", AudioAssetKind.Voice, $"Audio/Assets/voice_toa_reveal_{lang}.wav", "voice.toa.reveal"));
        }
    }
}
