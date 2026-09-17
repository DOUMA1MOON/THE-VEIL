using Game.Inventory.Interfaces;
namespace Game.Inventory.Integration;
public sealed class QuestIntegration
{
    private readonly IInventoryQuestProvider _inventory; public QuestIntegration(IInventoryQuestProvider inventory)=>_inventory=inventory??throw new ArgumentNullException(nameof(inventory));
    public bool HasItem(string itemId,int quantity=1)=>_inventory.HasItem(itemId,quantity); public bool HasInstance(string instanceId)=>_inventory.HasInstance(instanceId); public bool TryGrant(string itemId,int quantity=1)=>_inventory.TryGrant(itemId,quantity); public bool TryTake(string itemId,int quantity=1)=>_inventory.TryTake(itemId,quantity);
}
