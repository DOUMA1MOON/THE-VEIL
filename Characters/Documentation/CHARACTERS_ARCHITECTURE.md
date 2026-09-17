# Characters Architecture

`Characters/` is the foundation for player and future character entities. It contains no NPC, Combat, Inventory, Quests, Dialogue, Audio, Localization, SaveSystem, UI, Vehicles, Weather, AI, Story, Nexus or global Settings module.

## Structure

- `Core/` — identity, state, stats, transform and World-location value objects.
- `Player/` — player-controlled composition only.
- `Components/` — health and stamina focused components.
- `Movement/` — movement input/state/parameters; World remains authoritative for collision and final spatial acceptance.
- `Animation/` — animation slots, resource bindings and engine-neutral animation parameters.
- `Camera/` — third/first-person camera policy and collision-resolution contract.
- `Interaction/` — generic interactable contract and character interaction context.
- `Data/` — definitions, visual configuration, movement configuration, localization keys and save DTOs.
- `Interfaces/` — narrow contracts consumed by future systems and implemented by World/engine adapters.
- `Documentation/` — integration and expansion rules.

## Character responsibilities

A `Character` owns only character-domain state:

- stable `CharacterId`;
- localization keys for name, description, statuses and messages;
- gender and age;
- engine-neutral world transform;
- stable World location IDs (`RegionId`, `LocationId`, optional `PointOfInterestId`) and last known surface;
- state, availability, health and stamina;
- visual resource IDs;
- animation parameters;
- events for state/health/stamina/availability changes.

It does not own a map, region database, location hierarchy, physics world, quest graph, story state, dialogue tree, inventory collection, audio system or save storage.

## Dependency direction

`Characters` knows only `IWorldCharacterContext`. A concrete `World` implementation supplies that contract. Character movement proposes transforms and asks World whether they are valid; World remains the spatial authority.

No concrete World type is referenced by the Characters core, avoiding circular dependencies.
