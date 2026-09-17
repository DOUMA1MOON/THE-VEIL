using ToaGame.Settings.Core;
namespace ToaGame.Settings.Interface;
public interface ISettingsUi { void Open(); void Close(); void Refresh(SettingsState state); }
public interface ISettingsConfirmation { bool Confirm(string settingId, object oldValue, object newValue); }
