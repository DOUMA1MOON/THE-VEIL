using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Integration.Combat;
public interface ICombatSettingsContext { void Apply(SettingsState state); }
public sealed class CombatSettingsAdapter : ISettingApplier { private readonly ICombatSettingsContext _context; public CombatSettingsAdapter(ICombatSettingsContext context)=>_context=context; public void Apply(SettingsState state)=>_context.Apply(state); }
