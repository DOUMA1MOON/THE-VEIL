# Requirements Matrix

## Implemented in NPC
- Stable NPC IDs, identity, age, gender, profession, role, voice profile.
- Appearance resource IDs and background/story metadata.
- Personality traits plus behavioral scalar parameters.
- World references for region, location, POI/building, home, workplace, public places, shops, roads, danger/quest/restricted/faction territory IDs.
- Character composition using the supplied `Characters` module.
- Needs, perception, decision context, multi-transition state machine and simulation levels.
- Schedules with overnight entries, day-of-week filtering and weather overrides.
- Relations, reputation, important-event memory and story knowledge/secret flags.
- Dialogue, quest, faction, combat, save, audio, UI, weather, world-event and Nexus contracts.
- World-authoritative spawn resolution and NPC spawn slots from the supplied `World` module.
- Character movement and animation are delegated to `Characters`.
- No user-facing prose is embedded in gameplay data; names, roles, descriptions and UI state use localization keys.

## Owned by other modules
World owns world topology, objects, spatial authority, streaming and world events. Characters owns character health, stamina, movement, transform and animation. Combat, Quest, Dialogue, Save, Audio, UI, Weather, Faction, Navigation and Nexus remain external implementations.

## Deliberately not duplicated
NPC contains no second character framework, world registry, pathfinding implementation, combat system, quest database, dialogue database, save database, audio engine, UI system or Nexus implementation.


## v7 completion notes
- Navigation synchronizes destination World IDs when the destination resolves through the existing World provider.
- Schedule travel uses a pending arrival state so Work/Sleep/Eat/Rest/Quest actions start after arrival.
- Spawn slots are selected for location-level NPCs; CreateAndRegister rejects duplicate active NPC IDs.
- World streaming is bridged through the existing World streaming event types without owning streaming inside NPC.
- Need actions expose completion hooks; the owning interaction/object system remains responsible for the actual world action.
- Body type remains an NPC appearance resource and is exposed through an adapter because the existing Characters visual contract has no body-type field.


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
