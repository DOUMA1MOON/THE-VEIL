using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Integration.Localization;
public interface ILocalizationRuntime { void SetLanguage(string language); string CurrentLanguage {get;} }
public sealed class LocalizationSettingsAdapter : ISettingApplier { private readonly ILocalizationRuntime _runtime; public LocalizationSettingsAdapter(ILocalizationRuntime runtime)=>_runtime=runtime; public void Apply(SettingsState s){if(s.TryGet("language.current",out var v))_runtime.SetLanguage(v.As<string>());}}
