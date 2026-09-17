# Inventory Validation

Generation 11 invariants:

- `ItemInstance.InstanceId` is unique within an inventory save and across restored registered containers.
- Item quantity is never silently clamped; invalid persisted quantities are rejected.
- Add/Remove/Transfer operations preflight all local constraints before mutation.
- Save restore validates the complete snapshot before commit and restores the previous in-memory state if commit fails.
- Stackable item restore preserves the persisted instance ID and never creates a random replacement ID.
- Equipment access is owner-scoped and passes through the configured access policy.
- `Equip` and `SelectActiveWeapon` are separate concepts. Combat selects the active weapon explicitly.
- Combat reload is an explicit Begin/Complete/Cancel transaction tied to a concrete weapon instance.
- Magazine state is keyed by weapon instance ID, not weapon definition ID.
- Removing an item clears equipment, quick-slot, magazine, and reload references when the instance is actually destroyed.
- Persistent containers must implement `IInventorySnapshotParticipant` so Save/Restore can roll them back exactly.
- Character use validates all consumable effects and consumption before applying effects; no parallel health system is created.

- Item use requires an atomic character-effect provider for every state-changing effect; Inventory never applies a partial Health/Stamina effect.
- Equipment and QuickSlot events are observational and cannot turn a committed mutation into an exception.
- Transfer and quantity removal publish events only after mutation commit.
- Snapshot restore owns cloned ItemInstance objects so external snapshot references cannot mutate container state.
