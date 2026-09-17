using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Integration.Quests;
public interface IQuestsSettingsContext { void Apply(SettingsState state); }
public sealed class QuestsSettingsAdapter : ISettingApplier { private readonly IQuestsSettingsContext _context; public QuestsSettingsAdapter(IQuestsSettingsContext context)=>_context=context; public void Apply(SettingsState state)=>_context.Apply(state); }
