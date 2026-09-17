# SaveSystem

Independent C# orchestration layer for the modular game.

## Guarantees
- Save/Load, manual/quicksave/autosave
- configurable slot limit and autosave cooldown
- SHA-256 integrity checksum
- version migrations with pre-migration checksum validation
- primary + rotating backups and corruption recovery
- temporary-file validation before replacement
- per-slot synchronization
- World and Characters in dedicated sections; other modules in Modules
- Settings remain outside game-progress data

The module exposes `ISaveParticipant`, `ISaveCodec`, `ISaveMigration` and `ISaveSettingsStore` contracts without merging gameplay modules into SaveSystem.
