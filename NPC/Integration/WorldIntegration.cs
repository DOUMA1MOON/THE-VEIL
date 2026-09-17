using System;
using System.Collections.Generic;
using Game.Characters.Core;
using Game.Characters.Interfaces;
using Game.World.Core;
using Game.World.PointsOfInterest;
using Game.NPC.Interfaces;

namespace Game.NPC.Integration;

public sealed class WorldIntegration : INPCWorldProvider
{
    private readonly IWorldReadService _world;
    private readonly IWorldCharacterContext? _characterWorld;

    public WorldIntegration(IWorldReadService world, IWorldCharacterContext? characterWorld = null)
    {
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _characterWorld = characterWorld;
    }

    public bool TryResolveRegion(string id, out NPCWorldAnchor anchor)
    {
        if (TryId(id, out var wid) && _world.TryGetRegion(wid, out var r))
        {
            anchor = new(r.Id.Value, r.Id.Value, null, null, null, r.Bounds.Min.X, r.Bounds.Min.Y, r.Bounds.Min.Z);
            return true;
        }
        anchor = default!; return false;
    }

    public bool TryResolveLocation(string id, out NPCWorldAnchor anchor)
    {
        if (TryId(id, out var wid) && _world.TryGetLocation(wid, out var l))
        {
            anchor = new(l.Id.Value, l.RegionId.Value, l.Id.Value, null, null, l.Position.X, l.Position.Y, l.Position.Z);
            return true;
        }
        anchor = default!; return false;
    }

    public bool TryResolvePointOfInterest(string id, out NPCWorldAnchor anchor)
    {
        if (TryId(id, out var wid) && _world.TryGetPointOfInterest(wid, out var p))
        {
            anchor = new(p.Id.Value, p.RegionId.Value, p.LocationId?.Value, p.Id.Value, null, p.Position.X, p.Position.Y, p.Position.Z);
            return true;
        }
        anchor = default!; return false;
    }

    public bool TryResolveBuilding(string id, out NPCWorldAnchor anchor)
    {
        if (TryId(id, out var wid) && _world.TryGetPointOfInterest(wid, out var p) &&
            (p.Type == PointOfInterestType.Building || p.Type == PointOfInterestType.CorporateFacility))
        {
            anchor = new(p.Id.Value, p.RegionId.Value, p.LocationId?.Value, p.Id.Value, p.Id.Value, p.Position.X, p.Position.Y, p.Position.Z);
            return true;
        }
        anchor = default!; return false;
    }

    public bool TryResolveDestination(string id, out NPCWorldAnchor anchor)
    {
        if (string.IsNullOrWhiteSpace(id)) { anchor = default!; return false; }
        if (TryResolveBuilding(id, out anchor)) return true;
        if (TryResolvePointOfInterest(id, out anchor)) return true;
        if (TryResolveLocation(id, out anchor)) return true;
        return TryResolveRegion(id, out anchor);
    }

    public bool TryGetAuthoritativeSpawn(string regionId, string locationId, string? poiId, string? buildingId, out NPCWorldAnchor anchor)
    {
        if (!string.IsNullOrWhiteSpace(buildingId) && TryResolveBuilding(buildingId, out anchor))
            return anchor.RegionId == regionId && (string.IsNullOrWhiteSpace(locationId) || anchor.LocationId == locationId);
        if (!string.IsNullOrWhiteSpace(poiId) && TryResolvePointOfInterest(poiId, out anchor))
            return anchor.RegionId == regionId && (string.IsNullOrWhiteSpace(locationId) || anchor.LocationId == locationId);
        return TryResolveLocation(locationId, out anchor) && anchor.RegionId == regionId;
    }

    public bool TryResolveCurrentAnchor(string regionId, string locationId, string? poiId, string? buildingId, out NPCWorldAnchor anchor)
    {
        if (!string.IsNullOrWhiteSpace(buildingId) && TryResolveBuilding(buildingId, out anchor))
            return anchor.RegionId == regionId && anchor.LocationId == locationId;
        if (!string.IsNullOrWhiteSpace(poiId) && TryResolvePointOfInterest(poiId, out anchor))
            return anchor.RegionId == regionId && (string.IsNullOrWhiteSpace(locationId) || anchor.LocationId == locationId);
        return TryResolveLocation(locationId, out anchor) && anchor.RegionId == regionId;
    }

    public bool IsRestricted(string id) => TryGetAvailability(id, out var a) && a == TerritoryAvailability.Restricted;

    public bool IsDangerous(string id) => TryGetState(id, out var state) &&
        (state == WorldObjectState.Damaged || state == WorldObjectState.Ruined || state == WorldObjectState.Destroyed);

    public bool TryGetSpawnSlots(string locationId, out IReadOnlyList<CharacterTransformData> slots)
    {
        if (TryId(locationId, out var wid) && _world.TryGetLocation(wid, out var l))
        {
            var list = new List<CharacterTransformData>(l.NpcSpawnSlots.Count);
            foreach (var c in l.NpcSpawnSlots)
                list.Add(new CharacterTransformData((float)c.X, (float)c.Y, (float)c.Z, 0, 0, 0));
            slots = list;
            return true;
        }
        slots = Array.Empty<CharacterTransformData>();
        return false;
    }

    public bool IsAccessible(string id)
    {
        if (!TryId(id, out var wid)) return false;
        if (_world.TryGetRegion(wid, out var r)) return r.Availability == TerritoryAvailability.Available;
        if (_world.TryGetLocation(wid, out var l)) return l.Availability == TerritoryAvailability.Available;
        if (_world.TryGetPointOfInterest(wid, out var p)) return p.Availability == TerritoryAvailability.Available;
        return false;
    }

    public bool TryMove(string characterId, CharacterTransformData transform, out CharacterPositionData position)
    {
        if (_characterWorld is not null && _characterWorld.TrySetPosition(characterId, transform, out position)) return true;
        position = default;
        return false;
    }

    private static bool TryId(string id, out WorldId worldId)
    {
        if (string.IsNullOrWhiteSpace(id)) { worldId = default; return false; }
        try { worldId = WorldId.Create(id); return true; }
        catch (ArgumentException) { worldId = default; return false; }
    }

    private bool TryGetAvailability(string id, out TerritoryAvailability availability)
    {
        if (!TryId(id, out var wid)) { availability = TerritoryAvailability.Unknown; return false; }
        if (_world.TryGetRegion(wid, out var r)) { availability = r.Availability; return true; }
        if (_world.TryGetLocation(wid, out var l)) { availability = l.Availability; return true; }
        if (_world.TryGetPointOfInterest(wid, out var p)) { availability = p.Availability; return true; }
        availability = TerritoryAvailability.Unknown; return false;
    }

    private bool TryGetState(string id, out WorldObjectState state)
    {
        if (!TryId(id, out var wid)) { state = WorldObjectState.Unknown; return false; }
        if (_world.TryGetRegion(wid, out var r)) { state = r.State; return true; }
        if (_world.TryGetLocation(wid, out var l)) { state = l.State; return true; }
        if (_world.TryGetPointOfInterest(wid, out var p)) { state = p.State; return true; }
        state = WorldObjectState.Unknown; return false;
    }
}
