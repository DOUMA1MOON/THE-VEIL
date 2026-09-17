using Game.Inventory.Items;
namespace Game.Inventory.Interfaces;
/// <summary>All mutation methods are atomic: a failed Add/Remove operation makes no partial quantity change.</summary>
public interface IInventoryContainer
{
    string ContainerId { get; }
    InventoryState State { get; }
    IReadOnlyList<ItemInstance> Items { get; }
    bool CanAdd(ItemDefinition definition,int quantity=1);
    bool AddItem(ItemInstance item);
    bool AddQuantity(ItemDefinition definition,int quantity,out int added);
    bool RemoveItem(string instanceId,int quantity=1);
    bool RemoveQuantity(string itemId,int quantity,out int removed);
    bool TryGetItem(string instanceId,out ItemInstance item);
}
