# Integration

## Combat

Use the existing Combat contracts:

- `ICombatWeaponProvider`
- `ICombatEquipmentProvider`
- `ICombatAmmoMutator`
- `ICombatAmmoRefundProvider`
- `ICombatReloadProvider`

`Combat/WeaponSystem` remains authoritative for weapon definitions and combat behaviour. Inventory stores the concrete weapon item instance and magazine state. `CombatIntegration` never creates a second `WeaponSystem`.

For duplicate weapon definitions, Combat must first establish the active weapon through `TryGetCurrentWeapon` or `SetActiveWeapon`. Inventory deliberately refuses to guess between multiple instances with the same `weaponId`.

## Characters

`CharacterIntegration` calls the existing `Character.RestoreHealth` and `Character.RestoreStamina` state. No second health/stamina store is created.

## NPC

`NPCIntegration` binds an `NPCController` to an ordinary `InventoryManager`. NPC AI remains responsible for decisions; Combat remains responsible for attack execution.

## World / Pickup

`PickupSystem` implements the existing `IInteractable` contract. World remains the owner of the physical pickup object and can implement `IPickupLifecycle` to consume/despawn it after Inventory accepts the item.

## Containers

`ContainerSystem` stores references to externally owned containers. Save/restore never creates a replacement World object. A persistent container must be registered before restore and be empty at restore time.

## Save

Save captures exact instance IDs, equipment, quick slots, weapon magazine state, active weapon state and registered persistent containers. Restore is validation-first and uses exact insertion so persisted IDs survive unchanged.
