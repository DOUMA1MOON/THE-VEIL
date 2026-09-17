# NPC Architecture

NPC is a composition layer over `Characters.Core.Character`; it does not subclass or replace Character. World owns spatial truth. NPC stores stable World IDs and runtime transform only as a cache.

## Runtime flow
Perception/WorldEvents -> DecisionContext -> Behavior -> StateMachine -> Schedule/Needs/Navigation -> Characters movement/animation -> Memory/Relations.

## Ownership
- World: locations, POIs, availability, world events, navigation authority.
- Characters: health, stamina, movement, animation, transform.
- NPC: identity, personality, schedule, needs, AI orchestration, relationships, memory, NPC-facing integration contracts.
- Dialogue/Quest/Combat/Save/Audio/UI/Nexus: remain external owners.
