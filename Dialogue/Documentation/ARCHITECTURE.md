# Dialogue module

Dialogue is a data-driven orchestration layer. It does not own NPC memory, relationships, reputation, inventory, quests, combat, world state, time, or UI.

## Contracts
- `DialogueDefinition` / `DialogueNodeDefinition` / `DialogueChoiceDefinition` hold content.
- `DialogueCondition` queries external state through `DialogueRuntimeContext`.
- `DialogueConsequence` mutates external systems through their existing APIs.
- `DialogueEventBus` exposes lifecycle events for UI, audio, save, quests and analytics.
- `IKnowledgeStore` stores provenance-aware player/NPC knowledge.
- `IDialogueWorldState`, `IDialogueTimeProvider`, and `IDialogueCombatHistory` are replaceable adapters.

## Existing-project compatibility
- NPC: uses `INPCDialogueProvider`, `NPCController.PlayerRelationship`, `NPCController.Memory`.
- Quests: uses `QuestManager.StartQuest` and `QuestManager.HandleEvent`; no second quest system is introduced.
- Inventory: uses existing `IInventoryQuestProvider`.
- Combat: subscribes to existing `CombatEventBus`.
- World: uses existing `IWorldReadService` through an adapter.
- Characters: validates availability/state without replacing `Character`.
- Localization: RU/UZ/EN are represented by one shared dialogue localization interface.

## Story principle
Knowledge has a source and truth-status. The player sees only localized dialogue, never technical truth labels. The example starts with uncertainty and contradiction and does not expose Nexus.

## UI/audio
Core contains no concrete UI or audio dependency. `IDialogueUI` and `IDialogueAudioSink` are extension contracts only.

## Persistence
`DialogueSaveData` captures conversation state and player knowledge. NPC memory and quest state remain owned by their respective modules and are saved through those modules.