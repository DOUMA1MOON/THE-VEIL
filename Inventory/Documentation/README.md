# Inventory — Generation 11

Scalable authoritative Inventory module for the modular open-world project.

Generation 11 focuses on integration correctness and state integrity rather than adding another parallel gameplay system.

### Ownership

- Inventory owns item instances, quantities, durability, equipment references, quick slots and ammunition state.
- Combat owns combat behaviour, weapon definitions and reload timing.
- Characters owns character state and health/stamina.
- NPC owns AI and NPC lifecycle.
- World owns physical world objects and pickup/container lifecycle.

### External modules

The module references the existing `World`, `Characters`, `NPC` and `Combat` projects. Their source files are not copied or rewritten here.
