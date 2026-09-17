# NPC schedule compile fix

`NPCScheduleActivity` is defined in the Schedule domain namespace used by `NPCScheduleEntry`, `NPCScheduleManager`, and `NPCDecisionContext`. `NPCDecisionContext` also imports `Game.NPC.Core` for `NPCState`.

No existing module boundaries or gameplay contracts were removed.
