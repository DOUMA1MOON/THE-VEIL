# Nexus module

Nexus is a domain-level strategic AI/character system for the modular open-world project. It is not a second NPC AI, combat engine, quest engine, inventory system, or dialogue engine.

## Existing modules inspected

- World: `IWorldReadService`, `WorldId`, world availability/position contracts.
- Characters: character/world-position abstractions.
- NPC: `NPCController`, `NPCManager`, state machine, memory, and the existing `NexusIntegration`.
- Combat: `CombatEventBus`, `CombatEvent`, `ICombatThreatProvider`, combat interfaces.
- Inventory: `IInventoryQuestProvider`, inventory policy integration, existing `NexusIntegration`.
- Quests: `QuestManager`, `QuestEvent`, existing quest integration adapters and save architecture.
- Dialogue: `DialogueService`, `DialogueRuntimeContext`, knowledge store, save/state store, localization.

No duplicate quest, inventory, combat, NPC state machine, or dialogue session engine is introduced.

## Design

Core is framework-neutral .NET 8. Unity/Unreal adapters can depend on `Nexus` rather than the reverse.

### Key guarantees

- TOA protection has the highest default priority and is configurable.
- Priority conflicts are represented explicitly in `NexusDecisionContext`.
- Protocols and protocol conflicts are data-driven.
- Nexus knowledge is bounded by supplied observations; no omniscience is assumed.
- Player observation is stored as Nexus-specific memory, not copied into NPC memory.
- Security/access rules are explicit and serializable.
- Dialogue integration delegates to the production `DialogueService`.
- Quest integration delegates to `QuestManager`.
- Combat integration delegates to existing combat threat/events.
- NPC integration delegates to `NPCManager`/`NPCController`.
- Inventory integration delegates to `IInventoryQuestProvider`.
- World integration delegates to `IWorldReadService`.
- RU/UZ/EN Nexus system text is provided without placeholder translations.

## Important limitation

The current World contract does not expose a semantic `IsDangerous` property. Nexus therefore returns `false` rather than inventing danger data. A future World provider can implement this through `INexusWorldContext`.

## Build validation

The environment used to assemble this artifact does not contain the `dotnet` CLI, so a real compile/test run could not be executed here. The source was assembled against the inspected public APIs and includes a dedicated test project. The inability to run `dotnet build` is an environment limitation, not a claim that the code has been compiled successfully.
