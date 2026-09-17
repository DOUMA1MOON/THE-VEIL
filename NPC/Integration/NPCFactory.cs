using System;
using Game.Characters.Core;
using Game.Characters.Data;
using Game.Characters.Interfaces;
using Game.Characters.Movement;
using Game.NPC.AI;
using Game.NPC.Core;
using Game.NPC.Data;
using Game.NPC.Interfaces;

namespace Game.NPC.Integration;

public sealed class NPCFactory
{
    private readonly INPCWorldProvider _world;
    public NPCFactory(INPCWorldProvider world)=>_world=world??throw new ArgumentNullException(nameof(world));
    public NPCController Create(NPCData data)
    {
        if(data is null)throw new ArgumentNullException(nameof(data));
        if(!_world.TryGetAuthoritativeSpawn(data.World.RegionId,data.World.LocationId,data.World.PointOfInterestId,data.World.BuildingId,out var anchor))
            throw new InvalidOperationException($"World location cannot be resolved for NPC '{data.Identity.NpcId}'.");
        var transform=new CharacterTransformData((float)anchor.X,(float)anchor.Y,(float)anchor.Z,0,0,0);
        // Location-level NPCs use World-provided spawn slots; named POI/building NPCs use their authoritative anchor.
        if (string.IsNullOrWhiteSpace(data.World.PointOfInterestId) && string.IsNullOrWhiteSpace(data.World.BuildingId) &&
            _world.TryGetSpawnSlots(data.World.LocationId, out var slots) && slots.Count > 0)
        {
            var hash = StableHash(data.Identity.NpcId);
            var slotIndex = (int)(hash % (uint)slots.Count);
            transform = slots[slotIndex];
        }
        var position=new CharacterPositionData(anchor.RegionId,anchor.LocationId??data.World.LocationId,anchor.PointOfInterestId,SurfaceType.Unknown);
        var character=CharacterIntegration.CreateCharacter(data,transform,position);
        var npc = new NPCController(data,character,new NPCBehavior(_world),new NPCNeeds(),new NPCPerception(), world: _world);
        npc.SyncWorldMetadataFromCharacter();
        return npc;
    }
    public NPCController CreateAndRegister(NPCData data, NPCManager manager)
    {
        if (manager is null) throw new ArgumentNullException(nameof(manager));
        var npc = Create(data);
        if (!manager.Register(npc)) throw new InvalidOperationException($"NPC ID '{data.Identity.NpcId}' is already active.");
        return npc;
    }

    private static uint StableHash(string value)
    {
        unchecked
        {
            uint hash = 2166136261u;
            foreach (var c in value) hash = (hash ^ c) * 16777619u;
            return hash;
        }
    }

    public CharacterMovementController CreateMovement(NPCController npc,MovementSettings? settings,IWorldCharacterContext world)
    {if(npc is null)throw new ArgumentNullException(nameof(npc));return new CharacterMovementController(npc.Character,settings??new MovementSettings(),world??throw new ArgumentNullException(nameof(world)));}
}
