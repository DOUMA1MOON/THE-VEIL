# Localization

NPC contains no player-facing prose. Runtime-facing names, descriptions, professions, roles, states, dialogue references, quest references, reaction keys and animation/audio keys are identifiers.

Required locale coverage in the external Localization module:
- `ru` — Russian
- `en` — English
- `uz` — Uzbek

The NPC module does not ship a parallel localization database because Localization is an external module owner.

Recommended key families:
- `npc.name.*`
- `npc.description.*`
- `npc.profession.*`
- `npc.role.*`
- `npc.state.*`
- `npc.decision.*`
- `npc.dialogue.*`
- `npc.quest.*`
- `npc.reaction.*`
- `npc.audio.*`
- `npc.animation.*`
