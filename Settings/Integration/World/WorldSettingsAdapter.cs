using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Integration.World;
public interface IWorldSettingsContext { void Apply(SettingsState state); }
public sealed class WorldSettingsAdapter : ISettingApplier { private readonly IWorldSettingsContext _context; public WorldSettingsAdapter(IWorldSettingsContext context)=>_context=context; public void Apply(SettingsState state)=>_context.Apply(state); }
