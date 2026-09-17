using Game.Inventory.Interfaces;

namespace Game.Inventory.QuickSlots;

public sealed class QuickSlotSystem
{
    private readonly IInventoryContainer _inventory;
    private readonly Dictionary<int, string> _slots = new();
    private int _suppressionDepth;
    public int SlotCount { get; }
    public event Action<int,string?>? Changed;
    private void PublishChanged(int index, string? instanceId)
    {
        if (_suppressionDepth > 0) return;
        var handlers = Changed;
        if (handlers is null) return;
        foreach (Action<int,string?> handler in handlers.GetInvocationList())
        {
            try { handler(index, instanceId); } catch { }
        }
    }
    public IReadOnlyDictionary<int,string> Slots => _slots;
    public QuickSlotSystem(IInventoryContainer inventory, int slotCount = 4) { _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory)); SlotCount = Math.Max(1, slotCount); }
    public bool Assign(int index, string instanceId) { if (index < 1 || index > SlotCount || !_inventory.TryGetItem(instanceId, out _)) return false; _slots[index] = instanceId; PublishChanged(index, instanceId); return true; }
    public bool Clear(int index) { var removed = _slots.Remove(index); if (removed) PublishChanged(index, null); return removed; }
    public void ClearReferences(string instanceId) { foreach (var key in _slots.Where(x => x.Value == instanceId).Select(x => x.Key).ToList()) { _slots.Remove(key); PublishChanged(key, null); } }
    public string? Get(int index) => _slots.TryGetValue(index, out var id) ? id : null;
    internal IDisposable SuppressEvents()
    {
        _suppressionDepth++;
        return new Scope(this);
    }

    private sealed class Scope : IDisposable
    {
        private QuickSlotSystem? _owner;
        public Scope(QuickSlotSystem owner) => _owner = owner;
        public void Dispose()
        {
            if (_owner is null) return;
            if (_owner._suppressionDepth > 0) _owner._suppressionDepth--;
            _owner = null;
        }
    }

    internal void ClearAll()
    {
        foreach(var key in _slots.Keys.ToList())
        {
            _slots.Remove(key);
            PublishChanged(key,null);
        }
    }
}
