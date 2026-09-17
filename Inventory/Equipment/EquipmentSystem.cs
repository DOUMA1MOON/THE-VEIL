using System;
using Game.Inventory.Items;
using Game.Inventory.Interfaces;

namespace Game.Inventory.Core;

public sealed class EquipmentSystem : IInventoryEquipmentProvider
{
    private readonly IInventoryContainer _inventory;
    private readonly EquipmentRules _rules;
    private readonly IInventoryAccessPolicy? _policy;
    private readonly EquipmentState _state = new();
    private int _suppressionDepth;
    public event Action<EquipmentSlot,string?,string?>? Changed;

    private void PublishChanged(EquipmentSlot slot, string? previous, string? current)
    {
        if (_suppressionDepth > 0) return;
        var handlers = Changed;
        if (handlers is null) return;
        foreach (Action<EquipmentSlot,string?,string?> handler in handlers.GetInvocationList())
        {
            try { handler(slot, previous, current); } catch { }
        }
    }

    public EquipmentSystem(IInventoryContainer inventory, EquipmentRules? rules = null, IInventoryAccessPolicy? policy = null)
    { _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory)); _rules = rules ?? new(); _policy = policy; }

    public string? GetEquippedInstanceId(string entityId, EquipmentSlot slot)
        => IsOwner(entityId) ? _state.Get(slot) : null;

    public bool TryEquip(string entityId, string instanceId, EquipmentSlot slot)
    {
        if (!IsOwner(entityId) || !_inventory.TryGetItem(instanceId, out var item) || !_rules.CanEquip(item, slot)) return false;
        if (_policy is not null && !_policy.CanEquip(entityId, item, slot)) return false;
        if (_state.Equipped.Any(pair => pair.Value == instanceId && pair.Key != slot)) return false;
        var previous = _state.Get(slot);
        if (previous == instanceId) return true;
        _state.Set(slot, instanceId);
        PublishChanged(slot, previous, instanceId);
        return true;
    }

    public bool TryUnequip(string entityId, EquipmentSlot slot)
    {
        if (!IsOwner(entityId)) return false;
        var previous = _state.Get(slot);
        if (previous is null) return false;
        _state.Set(slot, null);
        PublishChanged(slot, previous, null);
        return true;
    }

    public bool TryGetEquipped(EquipmentSlot slot, out ItemInstance item)
    {
        item = null!;
        var id = _state.Get(slot);
        if (id is null) return false;
        return _inventory.TryGetItem(id, out item!);
    }

    public void RemoveReferences(string instanceId)
    {
        foreach (var pair in _state.Equipped.Where(x => x.Value == instanceId).ToList())
        { _state.Set(pair.Key, null); PublishChanged(pair.Key, instanceId, null); }
    }

    public EquipmentState State => _state;
    public bool CanEquip(ItemInstance item, EquipmentSlot slot) => item is not null && _rules.CanEquip(item, slot) && (_policy is null || _policy.CanEquip(_inventory.ContainerId, item, slot));

    internal IDisposable SuppressEvents()
    {
        _suppressionDepth++;
        return new Scope(this);
    }

    private sealed class Scope : IDisposable
    {
        private EquipmentSystem? _owner;
        public Scope(EquipmentSystem owner) => _owner = owner;
        public void Dispose()
        {
            if (_owner is null) return;
            if (_owner._suppressionDepth > 0) _owner._suppressionDepth--;
            _owner = null;
        }
    }

    internal bool RestoreExact(string entityId,EquipmentSlot slot,string instanceId)
    {
        if(!IsOwner(entityId)||!_inventory.TryGetItem(instanceId,out var item)||!_rules.CanEquip(item,slot))return false;
        if (_policy is not null && !_policy.CanEquip(entityId, item, slot)) return false;
        if(_state.Equipped.Any(pair=>pair.Value==instanceId&&pair.Key!=slot))return false;
        var previous=_state.Get(slot);
        if(previous==instanceId)return true;
        _state.Set(slot,instanceId);
        PublishChanged(slot,previous,instanceId);
        return true;
    }

    internal void ClearAll()
    {
        foreach (var pair in _state.Equipped.ToList())
        {
            _state.Set(pair.Key, null);
            PublishChanged(pair.Key, pair.Value, null);
        }
    }

    public bool TryGetArmor(string entityId, out Game.Combat.Defense.ArmorData armor) { armor = default!; return false; }
    private bool IsOwner(string entityId) => string.Equals(entityId, _inventory.ContainerId, StringComparison.Ordinal);
}
