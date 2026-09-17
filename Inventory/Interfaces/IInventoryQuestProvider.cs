namespace Game.Inventory.Interfaces;
public interface IInventoryQuestProvider
{
    bool HasItem(string itemId,int quantity=1);
    bool HasInstance(string instanceId);
    int GetQuantity(string itemId);
    bool TryGrant(string itemId,int quantity=1);
    bool TryTake(string itemId,int quantity=1);
}
