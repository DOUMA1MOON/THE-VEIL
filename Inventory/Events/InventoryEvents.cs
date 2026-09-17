namespace Game.Inventory.Core;
public sealed record InventoryEvent(InventoryEventType Type,string OwnerId,string? ItemId=null,string? InstanceId=null,int Quantity=0,string? Slot=null,string? PayloadKey=null);
