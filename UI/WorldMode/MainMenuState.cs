namespace Game.UI.WorldMode
{
    public sealed record MainMenuState(
        bool HasStorySave,
        bool HasFreeWorldSave,
        string NewGameLabelKey = "menu.new_game",
        string ContinueLabelKey = "menu.continue",
        string FreeWorldLabelKey = "menu.free_world",
        string SettingsLabelKey = "menu.settings",
        string ExitLabelKey = "menu.exit");
}
