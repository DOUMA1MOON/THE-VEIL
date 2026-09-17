namespace Game.Inventory.Tests;

/// <summary>
/// Generation 11 invariant checklist. These tests are intentionally framework-neutral so the
/// host game can run them with its existing test framework without adding a test dependency to Inventory.
/// </summary>
public static class InventoryInvariantTests
{
    public static string[] RequiredInvariants => new[]
    {
        "Invalid ItemInstance quantities are rejected instead of clamped.",
        "Stackable save restore preserves InstanceId exactly.",
        "Restore validates before commit and rolls back the previous runtime state on failure.",
        "Persistent containers require an exact snapshot participant for rollback.",
        "Equipment is owner-scoped and passes AccessPolicy before mutation.",
        "Equip does not implicitly select the active weapon; Combat selection is explicit.",
        "Magazine state is keyed by weapon InstanceId.",
        "Reload transaction remains tied to the same weapon instance until completion/cancel.",
        "Quick slots and equipment references are removed when an instance is destroyed.",
        "Consumable removal is preflighted before character effects are applied.",
        "Transfer requires snapshot-capable participants and restores both sides on any commit failure.",
        "Transfer rollback uses deep item snapshots, so partial stack quantity changes are restored exactly.",
        "Event subscriber exceptions cannot turn a committed mutation into a reported failure.",
        "Multi-effect item use requires an atomic effect provider and never applies a partial effect.",
        "Save rejects inconsistent durability/condition pairs and impossible active-weapon references.",
        "Persistent container restore replaces existing contents instead of requiring an empty container.",
        "Equip and active-weapon selection are separate operations.",
        "Atomic mutation scopes suppress intermediate Inventory, Equipment, QuickSlot, and container notifications until commit.",
        "Save capture rejects containers that cannot participate in exact rollback.",
        "Combat save validation resolves every saved weapon and active weapon before commit.",
        "Save capture rejects duplicate instance IDs across the inventory and persistent containers.",
        "Save capture emits the same schema version accepted by Restore.",
        "Reload completion always clears a stale transaction on success or failure.",
        "Clearing an active weapon through save restore removes the runtime active-weapon reference.",
        "Consumable character effects are applied only after successful inventory consumption, avoiding character rollback on inventory commit failure."
    };
}
