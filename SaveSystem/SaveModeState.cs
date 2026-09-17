namespace Game.SaveSystem
{
    public sealed record SaveModeState(
        bool HasStorySave,
        bool HasFreeWorldSave,
        string? StorySaveId = null,
        string? FreeWorldSaveId = null);
}
