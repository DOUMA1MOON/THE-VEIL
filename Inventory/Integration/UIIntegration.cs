using Game.Inventory.Items;
namespace Game.Inventory.Integration;
public sealed record InventoryUIState(string OwnerId,IReadOnlyList<ItemInstance> Items,float CurrentWeight,float MaxWeight,IReadOnlyDictionary<string,string> Equipped,IReadOnlyDictionary<int,string> QuickSlots,string? SelectedInstanceId);
public sealed class UIIntegration { public InventoryUIState Build(string ownerId,IReadOnlyList<ItemInstance> items,float currentWeight,float maxWeight,IReadOnlyDictionary<string,string> equipped,IReadOnlyDictionary<int,string> quickSlots,string? selectedInstanceId)=>new(ownerId,items,currentWeight,maxWeight,equipped,quickSlots,selectedInstanceId); }
