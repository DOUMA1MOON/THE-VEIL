# Architecture

InventoryManager -> InventoryContainer -> ItemInstance -> ItemDefinition.

EquipmentSystem owns equipped instance references. CombatIntegration implements the existing Combat provider/mutator contracts without creating a WeaponSystem or DefenseSystem. `IWeaponDefinitionResolver` resolves existing Combat `WeaponData` definitions.

Containers are all `IInventoryContainer`; this permits player inventories, NPC inventories, vehicle storage and world containers to share one framework.

No `Update` loop is used. State changes are explicit and event-driven.
