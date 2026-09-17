# Characters Expansion Contracts

The current module intentionally stops at character foundations. Future modules must integrate through narrow contracts and must not force Character to know their domain.

## NPC

Add `NPC/` later. NPC entities can compose or derive from `Character` without changing the World contract.

## Combat

Combat may consume Character ID, transform, position, state, stats and health-change APIs. Combat owns weapons, attacks, hit detection, damage rules and enemy logic.

## Inventory

Inventory may attach through a component/service boundary. Character does not own an item collection.

## Quests / Story / Dialogue

These systems can query `CharacterId`, transform, World position, state and `IsAvailable`. Characters contains no quest, story or dialogue logic. Event/contract boundaries should be preferred over direct dependencies.

## Audio

Audio can subscribe to Character state/health/movement events and combine them with `SurfaceType` for footsteps, running, jumping, falling, injuries and interactions. Characters contains no audio assets or audio playback code.

## Localization

Character names, descriptions, statuses and availability messages are localization keys. Characters never stores user-facing localized text and does not implement a localization provider.

## SaveSystem

`CharacterSaveData` contains stable value data only: character ID, transform, World location IDs, current health/stamina, state, availability and visual resource IDs. SaveSystem owns serialization, versioning, migration and storage.

## Camera

Characters provides third/first-person modes, follow target data, rotation, zoom distance and an `ICameraCollisionResolver` contract. Rendering, raycasts and engine camera objects remain outside Characters.
