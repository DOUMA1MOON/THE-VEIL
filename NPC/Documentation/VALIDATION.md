# Validation

The module is designed for the supplied World and Characters modules.

- `NPC/`, `World/`, and `Characters/` are sibling project directories.
- `NPC.csproj` references only `../World/World.csproj` and `../Characters/Characters.csproj`.
- NPC uses composition with `Game.Characters.Core.Character`; it does not subclass or replace Character.
- World IDs are authoritative; coordinates are runtime transform data only.
- World spawn slots are consumed through `IWorldReadService`; NPC does not own a parallel world map.
- Health, stamina, movement and animation remain owned by Characters.
- Combat, Dialogue, Quests, Save, Audio, UI, Weather, Factions, Navigation and Nexus remain external owners.
- Quest provider is declared once.
- Relationship restore replaces values rather than accumulating them.
- Save restore restores transform, World position, health, stamina, availability, NPC state, relations, memory, needs and story state.
- State machine supports multiple transitions from the same source state.
- Schedule selection accepts day-of-week and weather.
- NPC world links cover home, workplace, public places, shops, roads, danger zones, quest locations and faction territories without duplicating World data.
- User-facing strings are localization keys; no dialogue prose is embedded in NPC code.
- NPC simulation supports Full/Partial/Simplified/Offline levels.
- No absolute filesystem paths are used.

- Save state uses stable NPC state keys rather than enum member names.
- Building resolution checks the supplied World POI type instead of treating every POI as a building.


## Final validation notes
- Spawn policy validates population, slots, location availability, existing population, and unique story NPC protection.
- State transitions are explicit; dead and unavailable states are terminal for normal transitions.
- Save/restore includes runtime world position, current building resolution, relationships, needs, memory, story flags/background, and character visuals.
- Dialogue, quest, combat, audio, UI, weather, world, navigation, save, and Nexus remain integration contracts owned by their respective external modules.
- No absolute filesystem paths or gameplay-facing hard-coded dialogue strings are used.


## Final validation notes
- State transitions are explicit; terminal states are not given arbitrary gameplay transitions.
- Travel decisions carry an optional ArrivalState and only enter travel when a destination exists.
- Navigation resolves completed destinations through INPCWorldProvider and synchronizes authoritative Region/Location/POI/Building IDs.
- Location-level spawning uses existing World NpcSpawnSlots with deterministic, overflow-safe slot selection.
- CreateAndRegister rejects duplicate active NPC IDs.
- World streaming is integrated through existing WorldRegionLoadedEvent/WorldRegionUnloadedEvent; NPC does not own streaming.
- Need actions expose completion hooks; food/drink/rest/social world interactions remain owned by external systems.


## v8 hardening
- State transitions allow every non-terminal gameplay state to recover into another valid gameplay state, preventing schedule transitions from being blocked after interruptions.
- Spawn slot selection uses a stable FNV-1a hash rather than runtime-randomized string hashing.
- Character world metadata is synchronized back into NPC runtime data each simulation tick; building identity can be resolved through the World provider.
- Region streaming state is retained by NPCManager so a later distance update cannot accidentally reactivate an unloaded region.
- Save restore uses the canonical NPC state only; Character state is derived by the NPC-to-Character adapter.
- Need completion events are actually emitted after the need is reduced.
- Try-style World resolution no longer throws on malformed IDs.
- NPC identity/localization IDs are validated with the same formats required by Characters.
- Schedule entries, NPC stats, personality values, needs, relationships and runtime coordinates reject or ignore non-finite numeric input.

### Verification status
ZIP integrity and static source audits were performed. The environment used for this review does not contain the .NET SDK/compiler, so a native `dotnet build` could not be executed here.
