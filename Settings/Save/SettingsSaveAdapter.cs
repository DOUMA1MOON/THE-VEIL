using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Save;
public interface IGameSaveSettingsSection { SettingsState LoadSettings(); void SaveSettings(SettingsState state); void ClearSettings(); }
public sealed class GameSaveSettingsStore : ISettingsStore { private readonly IGameSaveSettingsSection _save; public GameSaveSettingsStore(IGameSaveSettingsSection save)=>_save=save; public SettingsState Load()=>_save.LoadSettings(); public void Save(SettingsState s)=>_save.SaveSettings(s); public void Clear()=>_save.ClearSettings(); }
