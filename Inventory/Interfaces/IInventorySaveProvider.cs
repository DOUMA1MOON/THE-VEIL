using Game.Inventory.Data;
namespace Game.Inventory.Interfaces;
public interface IInventorySaveProvider { string OwnerId { get; } InventorySaveData Capture(); bool Restore(InventorySaveData data); }
