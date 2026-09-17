# Versioned SaveData logical schema

```text
SaveData
├── SaveVersion
├── Metadata
│   ├── SlotId
│   ├── SaveType
│   ├── Timestamp
│   ├── PlayTime
│   └── DisplayName
├── Player / Characters runtime state
├── World runtime state / changed-state deltas
├── Modules
│   ├── NPC
│   ├── Inventory
│   ├── Combat
│   ├── Quests
│   ├── Dialogue
│   ├── Nexus
│   └── other dependent runtime modules
└── Checksum
```

Settings are intentionally outside this resettable game-save payload. Language and audio settings are therefore not deleted by deleting/starting a game slot.
