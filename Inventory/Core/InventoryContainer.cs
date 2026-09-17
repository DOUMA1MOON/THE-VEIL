using System;
using Game.Inventory.Items;
using Game.Inventory.Interfaces;
namespace Game.Inventory.Core;

/// <summary>Authoritative mutable item container. Mutation methods either complete or leave this container unchanged.</summary>
public class InventoryContainer : IInventoryContainer, IInventorySnapshotParticipant, IInventoryTransferParticipant
{
    private readonly List<ItemInstance> _items = new();
    private readonly Dictionary<string, ItemInstance> _byInstance = new(StringComparer.Ordinal);
    public string ContainerId { get; }
    public InventoryState State { get; } = new();
    public IReadOnlyList<ItemInstance> Items => _items.AsReadOnly();

    public InventoryContainer(string containerId, float maxWeight = 20f)
    {
        if (string.IsNullOrWhiteSpace(containerId)) throw new ArgumentException("Container ID is required.", nameof(containerId));
        ContainerId = containerId.Trim();
        SetMaxWeight(maxWeight);
    }

    public void SetMaxWeight(float maxWeight)
    {
        ValidateWeight(maxWeight);
        if (maxWeight + 0.0001f < State.CurrentWeight) throw new InvalidOperationException("Maximum weight cannot be lower than current weight.");
        State.MaxWeight = maxWeight; Recalculate();
    }

    public virtual bool CanAdd(ItemDefinition definition, int quantity = 1)
    {
        if (definition is null || !ValidateQuantity(quantity) || !ValidDefinitionWeight(definition)) return false;
        var projected = State.CurrentWeight + definition.Weight * quantity;
        return !float.IsNaN(projected) && !float.IsInfinity(projected) && projected <= State.MaxWeight + 0.0001f;
    }

    public virtual bool AddItem(ItemInstance item)
    {
        if (item is null || _byInstance.ContainsKey(item.InstanceId) || !CanAdd(item.Definition, item.Quantity)) return false;
        if (item.Definition.Stackable)
        {
            var remaining = item.Quantity;
            var merges = new List<(ItemInstance item, int amount)>();
            foreach (var existing in _items.Where(x => x.Definition.ItemId == item.Definition.ItemId && x.Quantity < x.Definition.MaxStack && CanMergeStack(x, item)))
            {
                var take = Math.Min(remaining, item.Definition.MaxStack - existing.Quantity);
                if (take > 0) { merges.Add((existing, take)); remaining -= take; }
                if (remaining == 0) break;
            }
            // Preflight has no external callbacks; commit cannot fail after this point.
            foreach (var merge in merges) merge.item.TryChangeQuantity(merge.item.Quantity + merge.amount);
            if (remaining > 0)
            {
                var copy = item.Clone(Guid.NewGuid().ToString("N"), remaining);
                _items.Add(copy); _byInstance[copy.InstanceId] = copy;
            }
        }
        else { var owned = item.CloneExact(); _items.Add(owned); _byInstance[owned.InstanceId] = owned; }
        Recalculate(); return true;
    }

    public virtual bool AddQuantity(ItemDefinition definition, int quantity, out int added)
    {
        added = 0;
        if (definition is null || !ValidateQuantity(quantity) || !CanAdd(definition, quantity)) return false;
        if (!definition.Stackable)
        {
            for (var i = 0; i < quantity; i++) { var item = new ItemInstance(Guid.NewGuid().ToString("N"), definition); _items.Add(item); _byInstance[item.InstanceId] = item; }
        }
        else
        {
            var remaining = quantity;
            foreach (var existing in _items.Where(x => x.Definition.ItemId == definition.ItemId && x.Quantity < definition.MaxStack && CanMergeGeneratedStack(x, definition)))
            {
                var take = Math.Min(remaining, definition.MaxStack - existing.Quantity);
                if (take > 0) { existing.TryChangeQuantity(existing.Quantity + take); remaining -= take; }
                if (remaining == 0) break;
            }
            while (remaining > 0)
            {
                var take = Math.Min(remaining, definition.MaxStack);
                var item = new ItemInstance(Guid.NewGuid().ToString("N"), definition, take);
                _items.Add(item); _byInstance[item.InstanceId] = item; remaining -= take;
            }
        }
        added = quantity; Recalculate(); return true;
    }

    public virtual bool RemoveItem(string instanceId, int quantity = 1)
    {
        if (!_byInstance.TryGetValue(instanceId, out var item) || !ValidateQuantity(quantity) || quantity > item.Quantity || !item.Definition.IsRemovable) return false;
        return RemoveItemCore(item, quantity);
    }

    public virtual bool RemoveQuantity(string itemId, int quantity, out int removed)
    {
        removed = 0;
        if (string.IsNullOrWhiteSpace(itemId) || !ValidateQuantity(quantity)) return false;
        var candidates = _items.Where(x => x.Definition.ItemId == itemId && x.Definition.IsRemovable).ToList();
        if (candidates.Sum(x => x.Quantity) < quantity) return false;
        var plan = new List<(ItemInstance item, int amount)>(); var remaining = quantity;
        foreach (var item in candidates) { var take = Math.Min(remaining, item.Quantity); plan.Add((item, take)); remaining -= take; if (remaining == 0) break; }
        if (remaining != 0) return false;
        foreach (var part in plan) { if (!RemoveItemCore(part.item, part.amount)) throw new InvalidOperationException("Internal removal invariant violated."); removed += part.amount; }
        return true;
    }

    public bool TryGetItem(string instanceId, out ItemInstance item) => _byInstance.TryGetValue(instanceId, out item!);
    public bool ContainsItem(string itemId, int quantity = 1) => quantity > 0 && _items.Where(x => x.Definition.ItemId == itemId).Sum(x => x.Quantity) >= quantity;

    protected bool RemoveItemCore(ItemInstance item, int quantity)
    {
        if (quantity == item.Quantity) { _byInstance.Remove(item.InstanceId); _items.Remove(item); }
        else if (!item.TryChangeQuantity(item.Quantity - quantity)) return false;
        Recalculate(); return true;
    }

    protected void Recalculate() { State.CurrentWeight = _items.Sum(x => x.Definition.Weight * x.Quantity); State.ItemCount = _items.Sum(x => x.Quantity); }
    public IReadOnlyList<ItemInstance> CaptureItemReferences() => _items.Select(x => x.CloneExact()).ToList();
    public float CaptureMaxWeight() => State.MaxWeight;
    public void RestoreSnapshot(IReadOnlyList<ItemInstance> items, float maxWeight) => RestoreReferences(items, maxWeight);
    public void ClearSnapshotState() => ClearAll();
    public bool RestoreExactItem(ItemInstance item) => RestoreExact(item);
    public bool TrySetSnapshotMaxWeight(float maxWeight) { try { ValidateWeight(maxWeight); SetMaxWeight(maxWeight); return true; } catch { return false; } }
    public virtual IDisposable BeginAtomicMutation() => NoOpScope.Instance;
    private sealed class NoOpScope : IDisposable
    {
        public static readonly NoOpScope Instance = new();
        public void Dispose() { }
    }
    internal bool RestoreExact(ItemInstance item)
    {
        if (item is null || _byInstance.ContainsKey(item.InstanceId) || item.Quantity < 1 || !CanAdd(item.Definition, item.Quantity)) return false;
        var owned=item.CloneExact(); _items.Add(owned); _byInstance[owned.InstanceId] = owned; Recalculate(); return true;
    }
    internal void ClearAll() { _items.Clear(); _byInstance.Clear(); Recalculate(); }
    internal void RestoreReferences(IEnumerable<ItemInstance> items, float maxWeight)
    {
        ValidateWeight(maxWeight); var list = items.ToList(); var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in list) { if (item is null || !ids.Add(item.InstanceId) || item.Quantity < 1 || item.Definition is null) throw new InvalidOperationException("Invalid snapshot."); }
        var weight = list.Sum(x => x.Definition.Weight * x.Quantity); if (weight > maxWeight + 0.0001f) throw new InvalidOperationException("Snapshot exceeds capacity.");
        _items.Clear(); _byInstance.Clear(); State.MaxWeight = maxWeight; foreach (var item in list) { var owned=item.CloneExact(); _items.Add(owned); _byInstance[owned.InstanceId] = owned; } Recalculate();
    }

    private static bool CanMergeGeneratedStack(ItemInstance left, ItemDefinition definition) => left.Definition.ItemId == definition.ItemId && left.Condition == ItemCondition.New && !definition.HasDurability && left.CustomData.Count == 0;
    private static bool CanMergeStack(ItemInstance left, ItemInstance right)
    {
        if (left.Definition.ItemId != right.Definition.ItemId || left.Durability != right.Durability || left.Condition != right.Condition || left.CustomData.Count != right.CustomData.Count) return false;
        return left.CustomData.All(pair => right.CustomData.TryGetValue(pair.Key, out var value) && string.Equals(value, pair.Value, StringComparison.Ordinal));
    }
    private static bool ValidateQuantity(int quantity) => quantity > 0;
    private static bool ValidDefinitionWeight(ItemDefinition definition) => definition.Weight >= 0 && !float.IsNaN(definition.Weight) && !float.IsInfinity(definition.Weight);
    private static void ValidateWeight(float value) { if (value < 0 || float.IsNaN(value) || float.IsInfinity(value)) throw new ArgumentOutOfRangeException(nameof(value)); }
}
