using Game.Inventory.Items; using Game.Inventory.Interfaces;
namespace Game.Inventory.Integration;
public sealed class NexusIntegration
{
    private readonly IInventoryAccessPolicy _policy; public NexusIntegration(IInventoryAccessPolicy policy)=>_policy=policy??throw new ArgumentNullException(nameof(policy));
    public bool CanUse(string ownerId,ItemInstance item)=>_policy.CanUse(ownerId,item); public bool CanEquip(string ownerId,ItemInstance item,EquipmentSlot slot)=>_policy.CanEquip(ownerId,item,slot);
}
