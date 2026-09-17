namespace Game.Nexus.Integration.Inventory;
using Game.Nexus.Interfaces;
using Game.Inventory.Interfaces;
public sealed class NexusInventoryIntegration:INexusInventoryContext
{
    private readonly IInventoryQuestProvider _inventory;
    public NexusInventoryIntegration(IInventoryQuestProvider inventory)=>_inventory=inventory??throw new ArgumentNullException(nameof(inventory));
    public bool HasItem(string id,int quantity=1)=>_inventory.HasItem(id,quantity);
    public bool HasInstance(string id)=>_inventory.HasInstance(id);
}
