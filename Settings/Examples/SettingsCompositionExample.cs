using ToaGame.Settings.Core;
using ToaGame.Settings.Save;
namespace ToaGame.Settings.Examples;
public static class SettingsCompositionExample { public static SettingsManager Create(string path){var store=new JsonSettingsStore(path);return new SettingsManager(store:store);} }
