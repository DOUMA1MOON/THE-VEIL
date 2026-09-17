namespace Game.Inventory.Loot;
public sealed record LootEntry(string ItemId,int MinQuantity,int MaxQuantity,float Weight=1f,bool Guaranteed=false);
