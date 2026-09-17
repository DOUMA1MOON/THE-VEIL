using Game.Inventory.Core;
using Game.Quests.Core;
using Game.Quests.Events;

namespace Game.Quests.Integrations;

/// <summary>Bridges authoritative inventory events to quest events. Pickup is intentionally explicit to avoid double-counting an Added event.</summary>
public sealed class QuestInventoryIntegration : IDisposable
{
    private readonly InventoryEventBus _bus;
    private readonly QuestManager _quests;
    private readonly Action<InventoryEvent> _handler;
    private readonly Action<Exception>? _onError;

    public QuestInventoryIntegration(InventoryEventBus bus, QuestManager quests, Action<Exception>? onError = null)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
        _quests = quests ?? throw new ArgumentNullException(nameof(quests));
        _onError = onError;
        _handler = OnInventoryEventSafe;
        _bus.Published += _handler;
    }

    private void OnInventoryEventSafe(InventoryEvent e)
    {
        try { OnInventoryEvent(e); }
        catch (Exception ex) { _onError?.Invoke(ex); }
    }

    private void OnInventoryEvent(InventoryEvent e)
    {
        if (e is null) return;
        if (string.IsNullOrWhiteSpace(e.ItemId)) return;
        if (e.Quantity < 1) return;
        var quantity = e.Quantity;
        switch (e.Type)
        {
            case InventoryEventType.Added:
                _quests.HandleEvent(new QuestEvent(QuestEventType.ItemAcquired, e.ItemId, e.InstanceId, quantity, e.OwnerId));
                break;
            case InventoryEventType.Used:
                _quests.HandleEvent(new QuestEvent(QuestEventType.ItemUsed, e.ItemId, e.InstanceId, quantity, e.OwnerId));
                break;
            case InventoryEventType.Removed:
                _quests.HandleEvent(new QuestEvent(QuestEventType.ItemRemoved, e.ItemId, e.InstanceId, quantity, e.OwnerId));
                break;
            case InventoryEventType.Pickup:
                // Pickup must be forwarded by gameplay only when the pickup itself is the authoritative event.
                break;
            case InventoryEventType.Transferred:
                // A transfer is not automatically a quest delivery. Delivery requires the NPC/gameplay layer
                // to explicitly call OnDelivered so ordinary inventory transfers cannot complete delivery quests.
                break;
        }
    }

    public bool OnPickup(string itemId, string? instanceId = null, int quantity = 1, string? ownerId = null)
    {
        if (string.IsNullOrWhiteSpace(itemId) || quantity < 1) return false;
        return _quests.HandleEvent(new QuestEvent(QuestEventType.ItemAcquired, itemId, instanceId, quantity, ownerId));
    }

    public bool OnDelivered(string itemId, string npcId, int quantity = 1, string? instanceId = null, string? playerId = null)
    {
        if (string.IsNullOrWhiteSpace(itemId) || string.IsNullOrWhiteSpace(npcId) || quantity < 1) return false;
        return _quests.HandleEvent(new QuestEvent(QuestEventType.ItemDelivered, itemId, npcId, quantity, playerId));
    }

    public void Dispose() => _bus.Published -= _handler;
}
