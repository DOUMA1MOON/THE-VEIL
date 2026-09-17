# SaveSystem

## Scope
SaveSystem owns orchestration, slots, atomic persistence, validation, checksums, backups, migrations, autosave throttling and dependency ordering. It does **not** own domain state.

## Game Save vs Settings
`SaveData` contains only runtime/game progress. Settings must be supplied by the existing Settings module through its own persistence path or an explicitly separate settings participant/storage. Resetting a slot therefore never clears language, graphics, controls, audio or accessibility settings.

## Participants
Each domain module adapts its existing save contract to `ISaveParticipant`; no domain module is merged into one Save class.

Recommended IDs and dependencies:
- World
- Characters -> World
- NPC -> World, Characters
- Inventory -> Characters
- Combat -> Characters, Inventory
- Quests -> World, Characters, NPC, Inventory
- Dialogue -> Characters, NPC, Quests
- Nexus -> World, Characters, Quests, Dialogue
- Audio -> none (runtime settings only if the existing architecture explicitly puts them in game state)
- Localization -> none (language is Settings, not game progress)
- Settings -> none, preferably outside game-save reset

## Load order
The dependency graph controls order. Metadata is validated first, then World/Characters/NPC/Inventory/Combat/Quests/Dialogue/Nexus and other independent participants. Dependencies are topologically sorted, and cycles/missing dependencies fail safely before restoration.

## Large open world
Participants should return runtime deltas/IDs/state, not static definitions. Static world meshes, immutable item definitions, dialogue tables, NPC archetypes and localization catalogs belong to content assets, not each save.

## Corruption handling
1. Write `.save.tmp`.
2. Decode and validate it, including checksum.
3. Rotate the previous valid save to `.bak1` (and older backups).
4. Atomically replace the target where supported; otherwise copy then delete temp.
5. On load, try primary, then backup. A failed load returns an error rather than crashing the game.

## Concurrency
Every slot has its own `ReentrantLock`. This prevents concurrent write/overwrite/delete/load races for the same slot while allowing independent slots to operate concurrently.

## Autosave
Autosave is event-triggered through `requestAutosave(...)` and throttled by a cooldown. Call it for quest completion, major story/world-state transitions, entering a new region, player death and other safe points. It intentionally does not write on every event.

## Versioning
`SaveVersion` is a schema version. Sequential `SaveMigration` objects upgrade old saves. A missing migration or unsupported future version is rejected safely.

## Integration note
The supplied project files available for inspection did not expose the requested World/Characters/NPC/etc. save interfaces; therefore this module deliberately uses a narrow adapter boundary rather than inventing or replacing those interfaces. Wire each existing interface to `ISaveParticipant` when the concrete module sources are available.
