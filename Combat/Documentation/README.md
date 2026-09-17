# Combat Module v5

`Combat/` is an independent combat module. `World/`, `Characters/`, and `NPC/` remain separate sibling modules and are never copied into Combat.

## Ownership boundaries
- **Characters** owns character identity, health, stamina, transform and base character state.
- **NPC** owns NPC AI, perception, relations, factions, simulation level and NPC lifecycle.
- **World** owns world IDs, coordinates, regions, locations and world read services.
- **Combat** owns attacks, hit resolution, damage calculation, defense, weapons, targeting, threat, combat states and combat events.
- Inventory, Quest, Story, Nexus, Audio, Animation, UI and Save remain external systems connected through interfaces/events.

## Entity registration
Use `Integration.CombatRegistration` to register a Character or NPC. It creates adapters only; it does not create a second health/stamina/world/AI system.

Each entity has its own health and stamina because the adapters delegate to that entity's existing `Character` object.

## Attack pipeline
`AttackRequest -> validation -> world/faction/story/Nexus checks -> target/receiver -> stamina/ammo reservation -> combat state -> hit detection -> critical/hit zone -> defense/armor/resistance -> damage -> authoritative Character/NPC state -> events`.

Failed pre-start transactions roll back stamina and, when Inventory implements `ICombatAmmoRefundProvider`, ammunition.

## Weapons and reload
Weapon cooldowns are keyed by `(entityId, weaponId)`. Reload timing belongs to Combat; the actual ammunition transaction is performed by Inventory through `ICombatAmmoMutator.TryReload` only when `ReloadSystem.Complete` is called.

## Targeting and threat
Target selection supports distance, visibility, faction relationship, threat, alive/dead state, combat state and external Story/Nexus policy. Threat decays and expired entries are removed.

## NPC simulation
Combat reads `NPCController.SimulationLevel` directly. It does not store a second simulation level. Full, Partial, Simplified and Offline have separate processing modes and configurable processing intervals.

## Environment
`WorldIntegration` consumes the existing World read service and optional engine/environment providers for line of sight, obstacles and combat-zone rules. Combat never creates its own coordinate system.

## Projectile boundary
`ProjectileSystem` provides an engine-neutral projectile lifecycle. Physics/collision is supplied by `IHitQueryProvider`; pooled engine objects can use `ICombatObjectPool<T>`.

## Events
Events include attack, hit/miss, damage, critical, block, dodge, parry, knockdown, death, defeat, combat lifecycle and reload lifecycle. `DamageReceived` sets `ActorId` to the victim while preserving SourceId/TargetId semantics.

## Adding content
- Add a weapon by registering `WeaponData`.
- Add an attack by creating `AttackData` and sending `AttackRequest`.
- Add a damage type through the extensible `DamageType` enum/data pipeline.
- Add a Character/NPC through `CombatRegistration`.
- Add external UI/Quest/Audio/Animation consumers through `EventIntegrationHub` or the dedicated interfaces.

## Validation
The module contains invariant tests and static integration checks. A complete `dotnet build` must be run in the target repository where the .NET SDK and all sibling project dependencies are installed.


### Final integration rules
- `World/`, `Characters/`, `NPC/` and `Combat/` remain independent modules.
- Combat never creates an unknown entity implicitly; entities are registered through `CombatRegistration`.
- Character and NPC position/world metadata are read from the authoritative Character world/transform state.
- NPC simulation level remains owned by `NPCController`; Combat only applies timing/detail policy.
- `AttackRejected` is used for validation/resource/system rejection; `AttackMissed` means an accepted attack executed but did not hit.
- Failed attack transactions refund reserved stamina/ammunition when the corresponding external refund providers are available.
- Projectile objects are returned to the configured external/engine-neutral pool on impact, expiry, despawn and clear.
