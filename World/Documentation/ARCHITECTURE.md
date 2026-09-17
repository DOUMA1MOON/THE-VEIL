# World module

## Scope
Only the `World` module exists at this stage. It owns world topology, static definitions, identifiers, locations, roads, points of interest, and contracts for future integration.

## Dependency rule
`World` has no dependency on Characters, NPC, Combat, Inventory, Quests, Dialogue, Nexus, Audio, Localization, Settings, SaveSystem, UI, Environment, Vehicles, Weather, AI, or Story. Future modules may depend on World contracts; World must not reference them.

## Structure
- `Core/` — identifiers, coordinates, enums, localized text keys, integration contracts.
- `Regions/` — region domain model.
- `Locations/` — universal location model.
- `Cities/` / `Villages/` — specialized location types built on `WorldLocation`.
- `Roads/` — topology and route data.
- `Terrain/` — reserved for terrain domain/data types; no engine-specific implementation yet.
- `Environment/` — reserved for world environment data; intentionally empty of future systems.
- `PointsOfInterest/` — POI model.
- `WorldData/` — definitions, registry, validation; data is separated from domain logic.
- `Documentation/` — module contracts and extension rules.

## IDs
Use stable IDs such as `region_001`, `location_village_001`, and `poi_001`. Names are localization keys and never the sole identity of an object.

## Localization
World stores `LocalizedTextKey`, not player-facing translated strings. A future Localization module can resolve keys for Uzbek, Russian, and English without changing World models.

## Save compatibility
Stable IDs plus explicit state/availability fields allow a future SaveSystem to store deltas by ID. World itself does not serialize save files.

## Streaming
`IWorldStreamingService` is a contract only. A future engine-specific implementation can load/unload regions or chunks without changing the domain models.

## Future integration
NPCs, quests, vehicles, weather, save/load and other systems should consume World through read contracts, IDs, coordinates, and events. Avoid adding references from World back to those modules.
