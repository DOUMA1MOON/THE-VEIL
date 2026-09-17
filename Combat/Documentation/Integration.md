# Combat Integration

World, Characters, NPC and Combat are independent modules. Combat never copies or owns authoritative Character, NPC or World state.

## Entity lifecycle
Use `CombatRegistration` to register a Character or NPC. Re-registering an entity first removes its previous Combat bindings. Unregister removes manager, damage, world, stamina, permission and entity bindings. Adapters subscribe to authoritative Character/NPC state events and implement `IDisposable`; Combat lifecycle must dispose them on removal.

## State ownership
Characters owns Character health/state. NPC owns NPC state and `NPCSimulationLevel`. Combat mirrors authoritative state through adapters; it does not create replacement state systems.

## Reload
`ICombatReloadProvider` is the preferred atomic Inventory transaction. `ICombatAmmoMutator` remains a compatible fallback.

## Projectile pooling
`ICombatObjectPool<T>` is the single pool boundary. `CombatObjectPool<T>` prevents duplicate returns. Engine adapters own engine objects.


## v8 hardening invariants

- `CombatManager` is the owner of adapter lifecycle subscriptions; replacement first detaches the previous notifier and disposal is idempotent.
- `CombatEntityRegistry` is a lookup registry and does not dispose adapters owned by `CombatManager`/`CombatRegistration`.
- Each active encounter gets an `EncounterId`; `CombatCompleted` is emitted only for completed outcomes, not an interruption/abort.
- Reload completion uses a single weapon-system commit boundary so ammunition is committed only while the reload token is still valid.
- Projectile runtime state is mutable while active, preventing stale immutable snapshots from being returned to a pool and then reused as live state.
- NPC integration does not mirror general Character `Idle` changes into Combat; only terminal/injury/stun states are propagated, avoiding cross-module state oscillation.
- Threat updates can receive the authoritative attack timestamp for deterministic replay/simulation.


## v9 lifecycle invariants
- Entity registration is transactional: a failed subsystem registration rolls back all Combat bindings.
- Duplicate registry bindings are rejected instead of silently replaced.
- Terminal authoritative states close the active encounter exactly once.
- Reload cancellation completes the Inventory-side transaction before local Combat state is removed.
- `CombatStateMachine.StateChanged` is the single internal state source; `CombatController.StateChanged` forwards it.
- Projectile pooling removes a projectile from the active set before returning it to the external pool.

## Registration atomicity
Entity registration is treated as a transaction. If any binding fails, only bindings created by that registration attempt are rolled back; unrelated existing bindings are not removed.

## Lethal damage
Death is authoritative in Characters/NPC. Combat mirrors an already-realized death and never prevents it unless an explicit non-lethal policy is supplied.
