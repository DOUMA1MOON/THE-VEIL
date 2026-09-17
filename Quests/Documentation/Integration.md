# Integration

## World
Передавайте World read API через `WorldQuestAdapter`. Quest System не изменяет World напрямую.

## Characters
Передавайте `ICharacter` через `CharacterQuestAdapter` для позиции и проверки локации.

## NPC
Используйте `NpcQuestProviderAdapter`, если NPC реализует `INPCQuestProvider`. Перед стартом квеста вызывается `CanReceiveQuest`; при изменении состояния вызывается `OnQuestStateChanged`.

## Combat
Подключите `QuestCombatIntegration` или `QuestCombatSink` к существующей Combat integration/event bus. `CombatEvent.Timestamp` интерпретируется как Unix milliseconds.

## Inventory
Используйте `InventoryQuestAdapter` для запросов к Inventory и **только** `QuestInventoryIntegration` как событийный мост. Не регистрируйте несколько Inventory→Quest мостов одновременно.

## Story state
Сюжетные флаги, которые должны быть видны нескольким квестам, создавайте как `new SetFlagEffect("flag", global: true)`. Локальные флаги остаются внутри `QuestState`.

## Save
`QuestSaveIntegration.CaptureJson()` и `RestoreJson()` сохраняют активные/завершённые/проваленные состояния, stage progress, локальные flags/variables и глобальные story flags/variables.


### Inventory event adapter
Use only `QuestInventoryIntegration` as the canonical Inventory event bridge. `QuestInventoryIntegration` is the only event bridge and should be registered once. The former duplicate event adapter has been removed.

### NPC controller
`NpcControllerQuestAdapter` accepts an optional notification callback. If the NPC runtime exposes `INPCQuestProvider`, prefer `NpcQuestProviderAdapter`, which forwards `CanReceiveQuest`, `GetAvailableQuestIds`, and `OnQuestStateChanged` directly.


## Inventory delivery rule
`InventoryEventType.Transferred` is never treated as `ItemDelivered`. Call `QuestInventoryIntegration.OnDelivered(itemId, npcId, ...)` only from the authoritative NPC/gameplay handoff. This prevents ordinary transfers from completing delivery quests.

## Choice events
After a choice is committed, `QuestEventType.ChoiceMade` is broadcast to other active quests. The selecting quest is excluded to prevent double-processing.


## Save compatibility
Unknown quest states are retained as orphaned save entries instead of being silently discarded. If the quest is reintroduced in a compatible repository, host code can migrate/restore it deliberately.

## Combat completion
`CombatCompleted` is forwarded through both Quest combat adapters as `EventSurvived` with `TargetId=EncounterId`. `Custom` remains reserved for genuinely custom gameplay events.
