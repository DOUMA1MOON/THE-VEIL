using Game.Inventory.Items; using Game.Inventory.Interfaces;
namespace Game.Inventory.Integration;
public sealed class StoryIntegration
{
    private readonly IInventoryAccessPolicy? _policy; public StoryIntegration(IInventoryAccessPolicy? policy=null)=>_policy=policy;
    public bool IsStoryItem(ItemInstance item)=>item.Definition.IsStoryItem; public bool IsRemovable(ItemInstance item)=>item.Definition.IsRemovable;
}
