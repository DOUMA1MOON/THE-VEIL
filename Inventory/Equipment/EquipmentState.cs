namespace Game.Inventory.Core;
public sealed class EquipmentState
{
    private readonly Dictionary<EquipmentSlot,string> _equipped=new();
    public IReadOnlyDictionary<EquipmentSlot,string> Equipped=>_equipped;
    public string? Get(EquipmentSlot slot)=>_equipped.TryGetValue(slot,out var id)?id:null;
    internal void Set(EquipmentSlot slot,string? id){if(string.IsNullOrWhiteSpace(id))_equipped.Remove(slot);else _equipped[slot]=id;}
}
