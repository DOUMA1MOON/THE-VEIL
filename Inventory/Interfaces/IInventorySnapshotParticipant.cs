using Game.Inventory.Items;
namespace Game.Inventory.Interfaces;
/// <summary>Provides an exact, owner-local snapshot contract used by atomic persistence and transfers.</summary>
public interface IInventorySnapshotParticipant
{
    IReadOnlyList<ItemInstance> CaptureItemReferences();
    float CaptureMaxWeight();
    void RestoreSnapshot(IReadOnlyList<ItemInstance> items, float maxWeight);
    void ClearSnapshotState();
    bool RestoreExactItem(ItemInstance item);
    bool TrySetSnapshotMaxWeight(float maxWeight);
    IDisposable BeginAtomicMutation();
}
