using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Integration.NPC;
public interface INPCSettingsContext { void Apply(SettingsState state); }
public sealed class NPCSettingsAdapter : ISettingApplier { private readonly INPCSettingsContext _context; public NPCSettingsAdapter(INPCSettingsContext context)=>_context=context; public void Apply(SettingsState state)=>_context.Apply(state); }
