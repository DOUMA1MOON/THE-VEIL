using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Integration.Inventory;
public interface IInventorySettingsContext { void Apply(SettingsState state); }
public sealed class InventorySettingsAdapter : ISettingApplier { private readonly IInventorySettingsContext _context; public InventorySettingsAdapter(IInventorySettingsContext context)=>_context=context; public void Apply(SettingsState state)=>_context.Apply(state); }
