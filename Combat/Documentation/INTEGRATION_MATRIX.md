# Integration Matrix

| Module/System | Existing owner | Combat boundary | Combat stores authoritative state? |
|---|---|---|---|
| World | `World` | `IWorldReadService`, `WorldIntegration`, world/environment providers | No |
| Characters | `Character` | `CharacterIntegration`, health/stamina/state adapters | No |
| NPC | `NPCController`, AI, factions | `NPCIntegration`, `NPCFactionAdapter`, `CombatSimulationScheduler` | No |
| Inventory | External | `ICombatWeaponProvider`, `ICombatAmmoMutator`, optional refund/reload providers | No |
| Quest | External | `ICombatQuestSink`, combat events | No |
| Story | External | `ICombatStoryRules`, target policy | No |
| Nexus | External | `INexusCombatRules`, target policy | No |
| Audio | External | `ICombatAudioProvider`, event hub | No |
| Animation | Characters/engine | `ICombatAnimationProvider` | No |
| UI | External | `ICombatUiSink`, combat events | No |
| Save | External | `ICombatSaveProvider` | Only requested persistent combat data |
