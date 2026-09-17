using System.Collections.Generic;
using Game.Characters.Core;

namespace Game.NPC.Interfaces;

public interface INPCWorldProvider
{
    bool TryResolveRegion(string regionId, out NPCWorldAnchor anchor);
    bool TryResolveLocation(string locationId, out NPCWorldAnchor anchor);
    bool TryResolvePointOfInterest(string poiId, out NPCWorldAnchor anchor);
    bool TryResolveBuilding(string buildingId, out NPCWorldAnchor anchor);
    bool IsAccessible(string objectId);
    bool IsRestricted(string objectId);
    bool IsDangerous(string objectId);
    bool TryGetAuthoritativeSpawn(string regionId, string locationId, string? poiId, string? buildingId, out NPCWorldAnchor anchor);
    bool TryResolveDestination(string destinationId, out NPCWorldAnchor anchor);
    bool TryGetSpawnSlots(string locationId, out IReadOnlyList<CharacterTransformData> slots);
    bool TryResolveCurrentAnchor(string regionId, string locationId, string? poiId, string? buildingId, out NPCWorldAnchor anchor);
}

public sealed record NPCWorldAnchor(string ObjectId, string RegionId, string? LocationId, string? PointOfInterestId, string? BuildingId, double X, double Y, double Z);
