using Game.Inventory.Items;
namespace Game.Inventory.Data;
public sealed record ItemSaveData(string InstanceId,string ItemId,int Quantity,float Durability,ItemCondition Condition,IReadOnlyDictionary<string,string> CustomData);
