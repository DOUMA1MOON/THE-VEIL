# Save System

Generation 11 uses a validation-first restore boundary.

1. Validate owner, version, capacities and item definitions.
2. Validate unique instance IDs across inventory and persistent containers.
3. Validate equipment compatibility and quick-slot references.
4. Validate weapon magazine bounds.
5. Build runtime `ItemInstance` objects without merging stackable entries.
6. Commit inventory, equipment, quick slots, weapon state and containers.
7. If commit fails, clear the newly restored runtime state and restore the previous container-independent configuration.

Persistent World containers are restored into existing registered containers. Inventory does not instantiate World objects.
