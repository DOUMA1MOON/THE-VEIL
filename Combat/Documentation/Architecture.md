# Combat Architecture

Combat is a dependency-inverted domain module. Existing modules remain owners of their domains.

```text
World -> location/coordinate facts
Characters -> base character state, health, stamina, animation state
NPC -> AI, perception, relations, factions, simulation level
Combat -> combat rules and results
External systems -> Inventory / Quest / Story / Nexus / Audio / UI / Save
```

The preferred flow is request-driven and event-driven. No Combat class writes to World or controls NPC decisions.

## Core components
- `CombatManager`: lifecycle registry and entity classification.
- `CombatController`: state machine and per-entity combat configuration.
- `CombatValidation`: cross-module validation.
- `CombatSimulationScheduler`: processing policy aligned with NPC simulation levels.
- `CombatThreatSystem`: replaceable threat table.
