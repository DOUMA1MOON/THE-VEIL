namespace Game.Inventory.Data;
public sealed record InventorySaveData(string OwnerId,float MaxWeight,IReadOnlyList<ItemSaveData> Items,IReadOnlyDictionary<string,string> Equipped,IReadOnlyDictionary<int,string> QuickSlots,IReadOnlyList<ContainerSaveData>? Containers=null,IReadOnlyList<WeaponStateSaveData>? Weapons=null,string? ActiveWeaponInstanceId=null,int Version=10);
