namespace Game.Inventory.Core;
public sealed class InventoryState
{
    public float CurrentWeight { get; internal set; }
    public float MaxWeight { get; internal set; }
    public int ItemCount { get; internal set; }
    public bool IsOverweight=>CurrentWeight>MaxWeight+0.0001f;
}
