using Game.Inventory.Interfaces;

namespace Game.Dialogue.Integration.Inventory;

public sealed class InventoryDialogueAdapter
{
    private readonly IInventoryQuestProvider _inventory;
    public InventoryDialogueAdapter(IInventoryQuestProvider inventory) => _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
    public bool HasItem(string id, int quantity = 1) => _inventory.HasItem(id, quantity);
    public int GetQuantity(string id) => _inventory.GetQuantity(id);
    public bool HasInstance(string id) => _inventory.HasInstance(id);
    public bool TryGrant(string id, int quantity = 1) => _inventory.TryGrant(id, quantity);
    public bool TryTake(string id, int quantity = 1) => _inventory.TryTake(id, quantity);
}