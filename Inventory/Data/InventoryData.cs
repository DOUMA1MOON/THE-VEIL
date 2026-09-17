using Game.Inventory.Items;
namespace Game.Inventory.Data;
public sealed record InventoryData(string OwnerId,float MaxWeight,IReadOnlyList<ItemInstance> Items);
