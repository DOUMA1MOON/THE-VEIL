namespace Game.Inventory.Pickup;
public sealed record PickupData(string PickupId,string ItemId,int Quantity=1,string? SourceWorldObjectId=null);
