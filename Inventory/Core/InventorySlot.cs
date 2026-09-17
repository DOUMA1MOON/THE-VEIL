using Game.Inventory.Items;
namespace Game.Inventory.Core;
public sealed class InventorySlot
{
    public int Index { get; }
    public ItemInstance? Item { get; private set; }
    public InventorySlot(int index){Index=index;}
    public bool IsEmpty=>Item is null;
    internal void Set(ItemInstance? item)=>Item=item;
}
