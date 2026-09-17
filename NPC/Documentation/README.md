# NPC Module

This module is the NPC simulation/integration layer for the supplied `World` and `Characters` modules. It is not a replacement for either module.

## Ownership
- `World` owns world topology, region/location/POI identity, availability, spawn slots, streaming and spatial authority.
- `Characters` owns Character, health, stamina, transform, movement and animation.
- `NPC` owns NPC identity, appearance metadata, archetypes, personality, schedule, needs, perception, decisions, relationships, memory, story knowledge and lifecycle orchestration.
- Combat, Dialogue, Quests, Save, Audio, UI, Weather, Factions and Nexus remain external owners.

## Localization
All game-facing names, descriptions, roles, professions, states, dialogue references and quest references are localization IDs/keys. The NPC module does not contain RU/EN/UZ prose. The external Localization system provides the Russian, English and Uzbek strings.

## World compatibility
The current supplied World implementation exposes regions, locations and points of interest. Buildings are represented by `WorldPointOfInterest` entries of building type, so `WorldIntegration` maps the existing building ID to that World object without creating a second building database.
