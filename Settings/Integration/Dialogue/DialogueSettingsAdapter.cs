using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Integration.Dialogue;
public interface IDialogueSettingsContext { void Apply(SettingsState state); }
public sealed class DialogueSettingsAdapter : ISettingApplier { private readonly IDialogueSettingsContext _context; public DialogueSettingsAdapter(IDialogueSettingsContext context)=>_context=context; public void Apply(SettingsState state)=>_context.Apply(state); }
