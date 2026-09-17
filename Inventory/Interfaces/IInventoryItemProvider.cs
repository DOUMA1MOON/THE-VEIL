using Game.Inventory.Items;
namespace Game.Inventory.Interfaces;
public interface IInventoryItemProvider { bool TryGetItem(string instanceId,out ItemInstance item); IReadOnlyList<ItemInstance> GetItems(ItemCategory? category=null); }
