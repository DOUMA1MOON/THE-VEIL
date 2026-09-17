using ToaGame.Settings.Core;
namespace ToaGame.Settings.Interfaces;
public interface ISettingsStore { SettingsState Load(); void Save(SettingsState state); void Clear(); }
public interface ISettingsEventSink { void Publish<T>(T evt); }
public interface ISettingApplier { void Apply(SettingsState state); }
