namespace Game.Inventory.Data;
public sealed record ContainerSaveData(string ContainerId,float MaxWeight,IReadOnlyList<ItemSaveData> Items);
