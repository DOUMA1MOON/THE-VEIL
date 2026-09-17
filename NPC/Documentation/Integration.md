# Integration

Reference the project from the repository root with `../World/World.csproj` and `../Characters/Characters.csproj`.

Create `WorldIntegration` from the existing `IWorldReadService`; pass `IWorldCharacterContext` to movement. Use `NPCFactory` only after World can resolve the NPC's stable region/location/POI/building IDs.

NPC does not instantiate or own World, Combat, Quest, Dialogue, Save, Audio, UI, Weather, Faction or Nexus systems. It only consumes provider interfaces.
