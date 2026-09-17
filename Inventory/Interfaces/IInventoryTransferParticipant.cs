using Game.Inventory.Items;
namespace Game.Inventory.Interfaces;
/// <summary>Opt-in participant required for a truly atomic cross-container transfer. The mutation scope suppresses intermediate notifications.</summary>
public interface IInventoryTransferParticipant : IInventorySnapshotParticipant { }
