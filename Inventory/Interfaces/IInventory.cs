using Game.Inventory.Items;
namespace Game.Inventory.Interfaces;
public interface IInventory : IInventoryContainer
{
    event Action<InventoryEvent>? Changed;
    bool CanRemove(string instanceId,int quantity=1);
    bool TryUse(string instanceId,string actorId,out ItemUseResult result);
    bool TryDrop(string instanceId,int quantity,out ItemInstance? dropped);
    bool TryTransfer(string instanceId,int quantity,IInventoryContainer target,out int transferred);
    bool TrySetDurability(string instanceId,float durability);
}
