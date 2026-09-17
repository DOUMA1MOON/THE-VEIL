using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Integration.Nexus;
public interface INexusSettingsContext { void Apply(SettingsState state); }
public sealed class NexusSettingsAdapter : ISettingApplier { private readonly INexusSettingsContext _context; public NexusSettingsAdapter(INexusSettingsContext context)=>_context=context; public void Apply(SettingsState state)=>_context.Apply(state); }
