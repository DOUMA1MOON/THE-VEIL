# Архитектура

Quest definition (immutable)
→ QuestManager
→ QuestState
→ QuestStageState
→ QuestObjective progress

Conditions читают интеграционные интерфейсы.
Effects изменяют QuestState или вызывают `IQuestEffectServices`.
Events являются входящими сигналами.
Repository хранит definitions.
Tracker предоставляет UI-представление.
Persistence сериализует только состояние.

### Масштабирование
Добавление 1000 квестов не требует изменения QuestManager: создаются новые definitions и регистрируются в repository.

### Разветвление
`QuestStage.Choices` — явный выбор игрока.
`QuestStage.Branches` — автоматическая маршрутизация после выполнения стадии.
Это позволяет отделять решение игрока от скрытых сюжетных условий.

### Ложная информация
Ложное утверждение NPC — обычный контент диалога. Quest System хранит только факт того, что игрок его услышал, и позже может открыть противоречащую улику. Она не обязана знать, какая версия является "истиной".
