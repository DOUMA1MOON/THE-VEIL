using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Integration.Characters;
public interface ICharactersSettingsContext { void Apply(SettingsState state); }
public sealed class CharactersSettingsAdapter : ISettingApplier { private readonly ICharactersSettingsContext _context; public CharactersSettingsAdapter(ICharactersSettingsContext context)=>_context=context; public void Apply(SettingsState state)=>_context.Apply(state); }
