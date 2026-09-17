using System;
using Game.Inventory.Data;
using Game.Inventory.Interfaces;
using Game.Inventory.Items;
using Game.Inventory.Core;
using Game.Inventory.Containers;

namespace Game.Inventory.Integration;

/// <summary>Validates the whole snapshot before commit and restores the exact previous state if any commit step fails.</summary>
public sealed class SaveIntegration : IInventorySaveProvider
{
    private readonly InventoryManager _inventory;
    private readonly Func<string,ItemDefinition?> _definitions;
    private readonly CombatSaveIntegration? _combatSave;
    private readonly ContainerSystem? _containers;
    public string OwnerId=>_inventory.OwnerId;
    public SaveIntegration(InventoryManager inventory,Func<string,ItemDefinition?> definitions,CombatSaveIntegration? combatSave=null,ContainerSystem? containers=null){_inventory=inventory??throw new ArgumentNullException(nameof(inventory));_definitions=definitions??throw new ArgumentNullException(nameof(definitions));_combatSave=combatSave;_containers=containers;}

    public InventorySaveData Capture()
    {
        if (_containers is not null)
            foreach (var container in _containers.Containers)
                if (container is not IInventorySnapshotParticipant)
                    throw new InvalidOperationException($"Container '{container.ContainerId}' does not support atomic snapshots and cannot be saved.");
        static ItemSaveData SaveItem(ItemInstance x)=>new(x.InstanceId,x.Definition.ItemId,x.Quantity,x.Durability,x.Condition,new Dictionary<string,string>(x.CustomData));
        var items=_inventory.Items.Select(SaveItem).ToList();
        var allIds=new HashSet<string>(StringComparer.Ordinal);
        foreach(var item in items) if(!allIds.Add(item.InstanceId)) throw new InvalidOperationException($"Duplicate inventory instance ID '{item.InstanceId}'.");
        var equipped=_inventory.Equipment.State.Equipped.ToDictionary(x=>x.Key.ToString(),x=>x.Value);
        var quick=new Dictionary<int,string>(_inventory.QuickSlots.Slots);
        var weapons=_combatSave is null?Array.Empty<WeaponStateSaveData>():_inventory.Items.Where(x=>x.Definition.ItemType==ItemType.Weapon).Select(x=>_combatSave.CaptureWeapon(x.InstanceId)).ToArray();
        var containers=_containers is null?Array.Empty<ContainerSaveData>():_containers.Containers.Select(c=>new ContainerSaveData(c.ContainerId,c.State.MaxWeight,c.Items.Select(SaveItem).ToList())).ToArray();
        foreach(var container in containers)
        {
            if(container.ContainerId==OwnerId) throw new InvalidOperationException($"Container '{container.ContainerId}' conflicts with inventory owner ID.");
            if(container.Items is null) throw new InvalidOperationException($"Container '{container.ContainerId}' has null item data.");
            foreach(var item in container.Items) if(!allIds.Add(item.InstanceId)) throw new InvalidOperationException($"Duplicate inventory/container instance ID '{item.InstanceId}'.");
        }
        return new InventorySaveData(_inventory.OwnerId,_inventory.State.MaxWeight,items,equipped,quick,containers,weapons,_combatSave?.CaptureActiveWeapon(),10);
    }

    public bool Restore(InventorySaveData data)
    {
        if(!TryPrepare(data,out var prepared))return false;
        var old=new RuntimeSnapshot(_inventory.CaptureItemReferences().ToList(),_inventory.State.MaxWeight,_inventory.Equipment.State.Equipped.ToDictionary(x=>x.Key,x=>x.Value),new Dictionary<int,string>(_inventory.QuickSlots.Slots),_combatSave is null?new():_inventory.Items.Where(x=>x.Definition.ItemType==ItemType.Weapon).Select(x=>_combatSave!.CaptureWeapon(x.InstanceId)).ToList(),_combatSave?.CaptureActiveWeapon());
        var oldContainers=new Dictionary<string,ContainerSnapshot>(StringComparer.Ordinal);
        if(_containers is not null)
            foreach(var c in _containers.Containers)
                if(c is IInventorySnapshotParticipant p)oldContainers[c.ContainerId]=new(p.CaptureItemReferences().ToList(),p.CaptureMaxWeight(),c);

        using var suppress=_inventory.SuppressEvents();
        using var equipmentSuppress=_inventory.Equipment.SuppressEvents();
        using var quickSuppress=_inventory.QuickSlots.SuppressEvents();
        var containerScopes = new List<IDisposable>();
        try
        {
            foreach (var pair in prepared.Containers) containerScopes.Add(((IInventorySnapshotParticipant)pair.Value).BeginAtomicMutation());
            _inventory.Equipment.ClearAll();_inventory.QuickSlots.ClearAll();_combatSave?.ClearRuntimeState();_inventory.ClearAll();_inventory.SetMaxWeight(data.MaxWeight);
            foreach(var item in prepared.Items)if(!_inventory.RestoreExact(item))throw new InvalidOperationException("Inventory restore failed.");
            foreach(var pair in data.Equipped)if(!Enum.TryParse<EquipmentSlot>(pair.Key,out var slot)||!_inventory.Equipment.TryEquip(OwnerId,pair.Value,slot))throw new InvalidOperationException("Equipment restore failed.");
            foreach(var pair in data.QuickSlots)if(!_inventory.QuickSlots.Assign(pair.Key,pair.Value))throw new InvalidOperationException("Quick slot restore failed.");
            if(_combatSave is not null){foreach(var w in data.Weapons??Array.Empty<WeaponStateSaveData>())if(!_combatSave.RestoreWeapon(w))throw new InvalidOperationException("Weapon restore failed.");if(!_combatSave.RestoreActiveWeapon(data.ActiveWeaponInstanceId))throw new InvalidOperationException("Active weapon restore failed.");}
            foreach(var pair in prepared.Containers)
            {
                var p=(IInventorySnapshotParticipant)pair.Value;
                p.ClearSnapshotState();
                if(!p.TrySetSnapshotMaxWeight(pair.Key.MaxWeight))throw new InvalidOperationException("Container capacity restore failed.");
                var containerIds=new HashSet<string>(StringComparer.Ordinal);
                foreach(var savedItem in pair.Key.Items)
                {
                    if(!TryCreateItem(savedItem,containerIds,out var item))throw new InvalidOperationException("Container item reconstruction failed.");
                    if(!p.RestoreExactItem(item))throw new InvalidOperationException("Container item restore failed.");
                }
            }
            foreach (var scope in containerScopes) scope.Dispose();
            return true;
        }
        catch
        {
            foreach (var scope in containerScopes) scope.Dispose();
            try
            {
                using var rollbackEquipmentSuppress = _inventory.Equipment.SuppressEvents();
                using var rollbackQuickSuppress = _inventory.QuickSlots.SuppressEvents();
                var rollbackContainerScopes = new List<IDisposable>();
                try
                {
                    foreach (var snapshot in oldContainers.Values) rollbackContainerScopes.Add(((IInventorySnapshotParticipant)snapshot.Container).BeginAtomicMutation());
                    _inventory.Equipment.ClearAll();_inventory.QuickSlots.ClearAll();_combatSave?.ClearRuntimeState();_inventory.ClearAll();_inventory.SetMaxWeight(old.MaxWeight);
                    foreach(var item in old.Items)if(!_inventory.RestoreExact(item))throw new InvalidOperationException("Inventory rollback failed.");
                    foreach(var pair in old.Equipped)if(!_inventory.Equipment.RestoreExact(OwnerId,pair.Key,pair.Value))throw new InvalidOperationException("Equipment rollback failed.");
                    foreach(var pair in old.Quick)if(!_inventory.QuickSlots.Assign(pair.Key,pair.Value))throw new InvalidOperationException("Quick rollback failed.");
                    if(_combatSave is not null){foreach(var w in old.Weapons)if(!_combatSave.RestoreWeapon(w))throw new InvalidOperationException("Combat rollback failed.");if(!_combatSave.RestoreActiveWeapon(old.ActiveWeapon))throw new InvalidOperationException("Active weapon rollback failed.");}
                    foreach(var snapshot in oldContainers.Values){var p=(IInventorySnapshotParticipant)snapshot.Container;p.RestoreSnapshot(snapshot.Items,snapshot.MaxWeight);}
                }
                finally
                {
                    for (var i = rollbackContainerScopes.Count - 1; i >= 0; i--) rollbackContainerScopes[i].Dispose();
                }
            }
            catch{return false;}
            return false;
        }
    }

    private bool TryPrepare(InventorySaveData data,out Prepared prepared)
    {
        prepared=new Prepared();
        try
        {
            if(data is null||data.OwnerId!=OwnerId||data.Items is null||data.Equipped is null||data.QuickSlots is null||data.Version!=10||data.MaxWeight<0||float.IsNaN(data.MaxWeight)||float.IsInfinity(data.MaxWeight))return false;
            var ids=new HashSet<string>(StringComparer.Ordinal);var weight=0f;
            foreach(var s in data.Items){if(!TryCreateItem(s,ids,out var item))return false;prepared.Items.Add(item);weight+=item.Definition.Weight*item.Quantity;if(float.IsNaN(weight)||float.IsInfinity(weight))return false;}
            if(weight>data.MaxWeight+0.0001f)return false;
            var equippedIds=new HashSet<string>(StringComparer.Ordinal);
            foreach(var pair in data.Equipped){if(!Enum.TryParse<EquipmentSlot>(pair.Key,out var slot)||!ids.Contains(pair.Value)||!prepared.Items.Any(x=>x.InstanceId==pair.Value)||!equippedIds.Add(pair.Value)||!_inventory.Equipment.CanEquip(prepared.Items.First(x=>x.InstanceId==pair.Value),slot))return false;}
            foreach(var pair in data.QuickSlots)if(pair.Key<1||pair.Key>_inventory.QuickSlots.SlotCount||!ids.Contains(pair.Value))return false;
            var weaponSet=prepared.Items.Where(x=>x.Definition.ItemType==ItemType.Weapon).Select(x=>x.InstanceId).ToHashSet(StringComparer.Ordinal);
            if(_combatSave is not null)
            {
                if(data.Weapons is null)return false;
                var savedWeapons=new HashSet<string>(StringComparer.Ordinal);
                foreach(var w in data.Weapons)
                {
                    if(w is null||!savedWeapons.Add(w.InstanceId)||!weaponSet.Contains(w.InstanceId)||w.CurrentMagazineAmmo<0)return false;
                    if(!_combatSave.CanRestoreWeapon(w))return false;
                }
                if(!savedWeapons.SetEquals(weaponSet))return false;
                if(data.ActiveWeaponInstanceId is not null&&(!weaponSet.Contains(data.ActiveWeaponInstanceId)||!data.Equipped.Values.Contains(data.ActiveWeaponInstanceId)))return false;
                if(!_combatSave.CanRestoreActiveWeapon(data.ActiveWeaponInstanceId))return false;
            }
            else if((data.Weapons is not null&&data.Weapons.Count!=0)||data.ActiveWeaponInstanceId is not null)return false;
            var expectedContainers=_containers is null?new HashSet<string>(StringComparer.Ordinal):_containers.Containers.Select(x=>x.ContainerId).ToHashSet(StringComparer.Ordinal);
            if(data.Containers is null)return _containers is null;
            if(_containers is null)return data.Containers.Count==0;
            var savedIds=new HashSet<string>(StringComparer.Ordinal);
            foreach(var saved in data.Containers)
            {
                if(saved is null||string.IsNullOrWhiteSpace(saved.ContainerId)||saved.ContainerId==OwnerId||!savedIds.Add(saved.ContainerId)||!expectedContainers.Contains(saved.ContainerId)||!_containers.TryGet(saved.ContainerId,out var c)||c is not IInventorySnapshotParticipant)return false;
                var list=PrepareContainer(saved,ids);
                prepared.Containers.Add((saved,c));prepared.ContainerIds.Add(saved.ContainerId);
                foreach(var item in list)if(!ids.Add(item.InstanceId))return false;
            }
            if(!savedIds.SetEquals(expectedContainers))return false;
            return true;
        }catch{return false;}
    }

    private bool TryCreateItem(ItemSaveData s,HashSet<string> ids,out ItemInstance item)
    {
        item=null!;if(string.IsNullOrWhiteSpace(s.InstanceId)||!ids.Add(s.InstanceId)||s.CustomData is null)return false;var d=_definitions(s.ItemId);if(d is null||s.Quantity<1||s.Quantity>(d.Stackable?d.MaxStack:1)||s.Durability<0||(d.HasDurability&&s.Durability>d.MaxDurability)||(!d.HasDurability&&s.Durability!=0))return false;if(d.HasDurability&&s.Condition!=ExpectedCondition(s.Durability,d.MaxDurability))return false;if(!d.HasDurability&&s.Condition!=ItemCondition.New)return false;item=new ItemInstance(s.InstanceId,d,s.Quantity,s.Durability,s.Condition,new Dictionary<string,string>(s.CustomData));return true;
    }
    private static ItemCondition ExpectedCondition(float durability,float max)=>durability<=0?ItemCondition.Broken:durability<max*.25f?ItemCondition.Damaged:durability<max*.75f?ItemCondition.Used:durability>=max*.99f?ItemCondition.New:ItemCondition.Good;

    private List<ItemInstance> PrepareContainer(ContainerSaveData saved,HashSet<string> globalIds){if(saved.MaxWeight<0||float.IsNaN(saved.MaxWeight)||float.IsInfinity(saved.MaxWeight))throw new InvalidOperationException();var result=new List<ItemInstance>();var local=new HashSet<string>(StringComparer.Ordinal);var weight=0f;foreach(var s in saved.Items){if(!TryCreateItem(s,local,out var item))throw new InvalidOperationException();result.Add(item);weight+=item.Definition.Weight*item.Quantity;}if(weight>saved.MaxWeight+0.0001f)throw new InvalidOperationException();return result;}

    private sealed class Prepared{public List<ItemInstance> Items{get;}=new();public List<(ContainerSaveData Key,IInventoryContainer Value)> Containers{get;}=new();public HashSet<string> ContainerIds{get;}=new(StringComparer.Ordinal);}
    private sealed record RuntimeSnapshot(List<ItemInstance> Items,float MaxWeight,Dictionary<EquipmentSlot,string> Equipped,Dictionary<int,string> Quick,List<WeaponStateSaveData> Weapons,string? ActiveWeapon);
    private sealed record ContainerSnapshot(List<ItemInstance> Items,float MaxWeight,IInventoryContainer Container);
}
