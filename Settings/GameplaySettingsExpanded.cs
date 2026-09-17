namespace Game.Settings
{
    public sealed record GameplaySettingsExpanded(
        bool Subtitles = true,
        bool Hints = true,
        bool AutoSave = true,
        bool ReduceMotion = false,
        float UiScale = 1.0f);
}
