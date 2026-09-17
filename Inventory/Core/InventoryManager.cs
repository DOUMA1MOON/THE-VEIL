using System;
using Game.Inventory.Items;
using Game.Inventory.Interfaces;
using Game.Inventory.QuickSlots;

namespace Game.Inventory.Core;

public sealed class InventoryManager : InventoryContainer, IInventory, IInventoryItemProvider, IInventoryQuestProvider
{
    private readonly InventoryEventBus _events;
    private readonly IInventoryAccessPolicy? _policy;
    private readonly IInventoryCharacterProvider? _character;
    private readonly Dictionary<string,ItemDefinition> _definitions = new(StringComparer.Ordinal);
    private int _eventSuppressionDepth;

    public string OwnerId => ContainerId;
    public event Action<InventoryEvent>? Changed;
    public EquipmentSystem Equipment { get; }
    public QuickSlotSystem QuickSlots { get; }

    public InventoryManager(string ownerId,float maxWeight=20f,IInventoryAccessPolicy? policy=null,InventoryEventBus? events=null,IInventoryCharacterProvider? character=null)
        : base(ownerId,maxWeight)
    {
        _policy=policy; _events=events??new(); _character=character;
        Equipment=new EquipmentSystem(this, policy: _policy); QuickSlots=new QuickSlotSystem(this);
        _events.Published+=(e)=> { if (_eventSuppressionDepth == 0) Changed?.Invoke(e); };
        Equipment.Changed += (slot, previous, current) => PublishEvent(new(current is null ? InventoryEventType.Unequipped : InventoryEventType.Equipped, OwnerId, InstanceId: current ?? previous, Slot: slot.ToString()));
        QuickSlots.Changed += (index, instanceId) => PublishEvent(new(InventoryEventType.QuickSlotChanged, OwnerId, InstanceId: instanceId, Slot: index.ToString()));
    }

    private void PublishEvent(InventoryEvent e) { if (_eventSuppressionDepth == 0) _events.Publish(e); }
    internal IDisposable SuppressEvents() { _eventSuppressionDepth++; return new EventScope(this); }
    public override IDisposable BeginAtomicMutation()
    {
        return new AtomicScope(SuppressEvents(), Equipment.SuppressEvents(), QuickSlots.SuppressEvents());
    }

    private sealed class AtomicScope : IDisposable
    {
        private IDisposable? _inventory;
        private IDisposable? _equipment;
        private IDisposable? _quickSlots;
        public AtomicScope(IDisposable inventory, IDisposable equipment, IDisposable quickSlots)
        { _inventory = inventory; _equipment = equipment; _quickSlots = quickSlots; }
        public void Dispose()
        {
            _quickSlots?.Dispose(); _quickSlots = null;
            _equipment?.Dispose(); _equipment = null;
            _inventory?.Dispose(); _inventory = null;
        }
    }
    private sealed class EventScope : IDisposable { private InventoryManager? _owner; public EventScope(InventoryManager owner)=>_owner=owner; public void Dispose(){if(_owner is null)return; if(_owner._eventSuppressionDepth>0)_owner._eventSuppressionDepth--; _owner=null;} }

    public void RegisterDefinition(ItemDefinition definition)
    {
        if (definition is null) throw new ArgumentNullException(nameof(definition));
        if (_definitions.TryGetValue(definition.ItemId, out var existing))
        {
            if (!DefinitionsEquivalent(existing, definition))
                throw new InvalidOperationException($"Conflicting item definition '{definition.ItemId}' is already registered.");
            return;
        }
        _definitions[definition.ItemId] = definition;
    }

    private static bool DefinitionsEquivalent(ItemDefinition a, ItemDefinition b)
        => a.ItemId == b.ItemId && a.ItemType == b.ItemType && a.Category == b.Category
        && a.DisplayNameKey == b.DisplayNameKey && a.DescriptionKey == b.DescriptionKey && a.IconId == b.IconId
        && a.Stackable == b.Stackable && a.MaxStack == b.MaxStack && a.Weight.Equals(b.Weight)
        && a.Value == b.Value && a.Rarity == b.Rarity && a.HasDurability == b.HasDurability
        && a.MaxDurability.Equals(b.MaxDurability) && a.IsQuestItem == b.IsQuestItem && a.IsStoryItem == b.IsStoryItem
        && a.IsRemovable == b.IsRemovable && a.IsDroppable == b.IsDroppable;

    public bool TryGetDefinition(string itemId,out ItemDefinition definition)=>_definitions.TryGetValue(itemId,out definition!);

    public override bool AddItem(ItemInstance item)
    {
        if (item is null || (_policy is not null&&!_policy.CanAdd(OwnerId,item.Definition)) || !CanAdd(item.Definition,item.Quantity)) return false;
        RegisterDefinition(item.Definition);
        var ok=base.AddItem(item);
        if(ok)PublishEvent(new(InventoryEventType.Added,OwnerId,item.Definition.ItemId,item.Definition.Stackable ? null : item.InstanceId,item.Quantity));
        return ok;
    }

    public override bool AddQuantity(ItemDefinition definition,int quantity,out int added)
    {
        added=0;
        if(definition is null||quantity<1||(_policy is not null&&!_policy.CanAdd(OwnerId,definition))||!base.CanAdd(definition,quantity))return false;
        RegisterDefinition(definition);
        var ok=base.AddQuantity(definition,quantity,out added);
        if(ok)PublishEvent(new(InventoryEventType.Added,OwnerId,definition.ItemId,null,quantity));
        return ok;
    }

    public bool CanRemove(string instanceId,int quantity=1)
        => TryGetItem(instanceId,out var i)&&quantity>0&&quantity<=i.Quantity&&i.Definition.IsRemovable&&(_policy is null||_policy.CanRemove(OwnerId,i));

    public override bool RemoveItem(string instanceId,int quantity=1)
    {
        if(!CanRemove(instanceId,quantity)||!TryGetItem(instanceId,out var item))return false;
        var removeWhole=quantity==item.Quantity;
        if(!base.RemoveItem(instanceId,quantity))return false;
        if(removeWhole){Equipment.RemoveReferences(instanceId);QuickSlots.ClearReferences(instanceId);}
        PublishEvent(new(InventoryEventType.Removed,OwnerId,item.Definition.ItemId,instanceId,quantity));
        return true;
    }

    public override bool RemoveQuantity(string itemId,int quantity,out int removed)
    {
        removed=0;
        if(quantity<1||string.IsNullOrWhiteSpace(itemId))return false;
        var candidates=Items.Where(x=>x.Definition.ItemId==itemId&&x.Definition.IsRemovable&&(_policy is null||_policy.CanRemove(OwnerId,x))).ToList();
        if(candidates.Sum(x=>x.Quantity)<quantity)return false;
        var snapshot=CaptureItemReferences().ToList();
        var weight=State.MaxWeight;
        var equipmentSnapshot=new Dictionary<EquipmentSlot,string>(Equipment.State.Equipped);
        var quickSnapshot=new Dictionary<int,string>(QuickSlots.Slots);
        var plan=new List<(string id,int amount)>(); var remaining=quantity;
        foreach(var item in candidates){var take=Math.Min(remaining,item.Quantity);plan.Add((item.InstanceId,take));remaining-=take;if(remaining==0)break;}
        try
        {
            using(var suppress=SuppressEvents())
            {
                foreach(var part in plan) if(!base.RemoveItem(part.id,part.amount)) throw new InvalidOperationException("Atomic removal invariant violated.");
            }
            removed=quantity;
        }
        catch
        {
            using(var suppress=SuppressEvents())
            using(var equipmentSuppress=Equipment.SuppressEvents())
            using(var quickSuppress=QuickSlots.SuppressEvents())
            {
                ClearAll(); SetMaxWeight(weight);
                foreach(var item in snapshot) if(!RestoreExact(item)) throw new InvalidOperationException("Inventory removal rollback failed.");
                Equipment.ClearAll();
                foreach(var pair in equipmentSnapshot) if(!Equipment.RestoreExact(OwnerId,pair.Key,pair.Value)) throw new InvalidOperationException("Equipment removal rollback failed.");
                QuickSlots.ClearAll();
                foreach(var pair in quickSnapshot) if(!QuickSlots.Assign(pair.Key,pair.Value)) throw new InvalidOperationException("Quick slot removal rollback failed.");
            }
            removed=0; return false;
        }
        foreach(var part in plan) PublishEvent(new(InventoryEventType.Removed,OwnerId,itemId,part.id,part.amount));
        foreach(var part in plan){if(!HasInstance(part.id)){Equipment.RemoveReferences(part.id);QuickSlots.ClearReferences(part.id);}}
        return true;
    }

    public bool TryUse(string instanceId,string actorId,out ItemUseResult result)
    {
        result=default;
        if(!string.Equals(actorId,OwnerId,StringComparison.Ordinal)||!TryGetItem(instanceId,out var item)) return false;
        if(_policy is not null&&!_policy.CanUse(OwnerId,item)) return false;
        var removeOnUse=GetRemoveOnUse(item);
        if(removeOnUse&&!CanRemove(instanceId,1)) return false;
        if(!ItemUseSystem.CanUse(this,actorId,item,_character,out var preflight)) { result=preflight; return false; }
        var snapshot=CaptureItemReferences().ToList(); var weight=State.MaxWeight;
        var equipmentSnapshot=new Dictionary<EquipmentSlot,string>(Equipment.State.Equipped);
        var quickSnapshot=new Dictionary<int,string>(QuickSlots.Slots);
        try
        {
            using(var atomic=BeginAtomicMutation())
            {
                // Consume first. If the character effect later fails, restore only Inventory-side state.
                // This prevents a failed inventory commit from ever requiring a Character rollback.
                if(removeOnUse && !base.RemoveItem(instanceId,1))
                    throw new InvalidOperationException("Inventory use consumption invariant violated.");
                result=ItemUseSystem.Apply(this,actorId,item,_character,false);
                if(!result.Success)
                    throw new InvalidOperationException(result.ResultKey??"inventory.use.effects_failed");
            }
        }
        catch
        {
            try
            {
                using(var atomic=BeginAtomicMutation())
                {
                    ClearAll(); SetMaxWeight(weight);
                    foreach(var saved in snapshot) if(!RestoreExact(saved)) throw new InvalidOperationException("Inventory use rollback failed.");
                    Equipment.ClearAll();
                    foreach(var pair in equipmentSnapshot) if(!Equipment.RestoreExact(OwnerId,pair.Key,pair.Value)) throw new InvalidOperationException("Equipment use rollback failed.");
                    QuickSlots.ClearAll();
                    foreach(var pair in quickSnapshot) if(!QuickSlots.Assign(pair.Key,pair.Value)) throw new InvalidOperationException("Quick slot use rollback failed.");
                }
            }
            catch { result=new(false,0,"inventory.use.rollback_failed"); return false; }
            result=new(false,0,"inventory.use.failed"); return false;
        }
        result=removeOnUse?new(true,1,"inventory.use.success"):new(true,0,"inventory.use.success");
        if(removeOnUse) PublishEvent(new(InventoryEventType.Used,OwnerId,item.Definition.ItemId,instanceId,1));
        else PublishEvent(new(InventoryEventType.Used,OwnerId,item.Definition.ItemId,instanceId,0));
        return true;
    }

    private static bool GetRemoveOnUse(ItemInstance item)
    {
        if(item.CustomData.TryGetValue("removeOnUse",out var raw)&&bool.TryParse(raw,out var parsed)) return parsed;
        return true;
    }

    public bool TryDrop(string instanceId,int quantity,out ItemInstance? dropped)
    {
        dropped=null;
        if(!CanRemove(instanceId,quantity)||!TryGetItem(instanceId,out var item)||!item.Definition.IsDroppable)return false;
        var clone=item.Clone(Guid.NewGuid().ToString("N"),quantity);
        if(!RemoveItem(instanceId,quantity))return false;
        dropped=clone;
        PublishEvent(new(InventoryEventType.Dropped,OwnerId,item.Definition.ItemId,instanceId,quantity));
        return true;
    }

    public bool TryTransfer(string instanceId,int quantity,IInventoryContainer target,out int transferred)
    {
        transferred=0;
        if(target is null||ReferenceEquals(target,this)||!CanRemove(instanceId,quantity)||!TryGetItem(instanceId,out var source))return false;
        if(target is not IInventoryTransferParticipant targetTx)return false;
        var sourceTx=(IInventoryTransferParticipant)this;
        if(!target.CanAdd(source.Definition,quantity))return false;
        var sourceSnapshot=sourceTx.CaptureItemReferences().ToList();
        var sourceWeight=sourceTx.CaptureMaxWeight();
        var sourceEquipmentSnapshot=new Dictionary<EquipmentSlot,string>(Equipment.State.Equipped);
        var sourceQuickSnapshot=new Dictionary<int,string>(QuickSlots.Slots);
        var targetSnapshot=targetTx.CaptureItemReferences().ToList();
        var targetWeight=targetTx.CaptureMaxWeight();
        var moved=source.Clone(Guid.NewGuid().ToString("N"),quantity);
        try
        {
            using(var sourceSuppress=sourceTx.BeginAtomicMutation())
            using(var targetSuppress=targetTx.BeginAtomicMutation())
            {
                if(!RemoveItem(instanceId,quantity))return false;
                if(!target.AddItem(moved))throw new InvalidOperationException("Target transfer acceptance invariant violated.");
                transferred=quantity;
            }
        }
        catch
        {
            using(var sourceSuppress=sourceTx.BeginAtomicMutation())
            using(var targetSuppress=targetTx.BeginAtomicMutation())
            {
                sourceTx.RestoreSnapshot(sourceSnapshot,sourceWeight);
                Equipment.ClearAll();
                foreach(var pair in sourceEquipmentSnapshot) if(!Equipment.RestoreExact(OwnerId,pair.Key,pair.Value)) throw new InvalidOperationException("Equipment transfer rollback failed.");
                QuickSlots.ClearAll();
                foreach(var pair in sourceQuickSnapshot) if(!QuickSlots.Assign(pair.Key,pair.Value)) throw new InvalidOperationException("Quick slot transfer rollback failed.");
                targetTx.RestoreSnapshot(targetSnapshot,targetWeight);
            }
            transferred=0;
            return false;
        }
        PublishEvent(new(InventoryEventType.Transferred,OwnerId,source.Definition.ItemId,instanceId,quantity));
        return true;
    }

    public bool TrySetDurability(string instanceId,float durability)
    {
        if(!TryGetItem(instanceId,out var item)||!item.Definition.HasDurability)return false;
        if(!item.TrySetDurability(durability))return false;
        PublishEvent(new(InventoryEventType.DurabilityChanged,OwnerId,item.Definition.ItemId,instanceId,0));
        return true;
    }

    public IReadOnlyList<ItemInstance> GetItems(ItemCategory? category=null)=>category is null?Items:Items.Where(x=>x.Definition.Category==category).ToList();
    public bool HasItem(string itemId,int quantity=1)=>ContainsItem(itemId,quantity);
    public bool HasInstance(string instanceId)=>TryGetItem(instanceId,out _);
    public int GetQuantity(string itemId)=>Items.Where(x=>x.Definition.ItemId==itemId).Sum(x=>x.Quantity);
    public bool TryGrant(string itemId,int quantity=1)=>TryGetDefinition(itemId,out var d)&&AddQuantity(d,quantity,out var added)&&added==quantity;
    public bool TryTake(string itemId,int quantity=1)=>RemoveQuantity(itemId,quantity,out var removed)&&removed==quantity;
}
