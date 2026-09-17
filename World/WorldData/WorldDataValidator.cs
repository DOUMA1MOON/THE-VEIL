using System.Text.RegularExpressions;
using Game.World.Core;
using Game.World.Locations;

namespace Game.World.WorldData;

public static class WorldDataValidator
{
    public static IReadOnlyList<string> Validate(WorldDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var errors = new List<string>();
        if (definition.Regions is null) errors.Add("Regions collection cannot be null.");
        if (definition.Locations is null) errors.Add("Locations collection cannot be null.");
        if (definition.PointsOfInterest is null) errors.Add("Points-of-interest collection cannot be null.");
        if (definition.Roads is null) errors.Add("Roads collection cannot be null.");
        if (errors.Count > 0) return errors;

        // The null checks above establish the runtime invariant; the local non-null
        // references also make that invariant explicit to the nullable analyzer.
        var regions = definition.Regions!;
        var locations = definition.Locations!;
        var pointsOfInterest = definition.PointsOfInterest!;
        var roads = definition.Roads!;

        var allIds = new HashSet<WorldId>();
        ValidateIds(regions.Select(x => x.Id), "region", allIds, errors);
        ValidateIds(locations.Select(x => x.Id), "location", allIds, errors);
        ValidateIds(pointsOfInterest.Select(x => x.Id), "point of interest", allIds, errors);
        ValidateIds(roads.Select(x => x.Id), "road", allIds, errors);

        var regionIds = regions.Select(x => x.Id).ToHashSet();
        var locationIds = locations.Select(x => x.Id).ToHashSet();
        var poiIds = pointsOfInterest.Select(x => x.Id).ToHashSet();

        foreach (var region in regions)
        {
            RequireKey(region.Id, region.NameKey, "name", errors);
            RequireKey(region.Id, region.DescriptionKey, "description", errors);
            RequireKey(region.Id, new LocalizedTextKey(region.ClimateKey), "climate", errors);
            foreach (var id in region.LocationIds)
                RequireReference(region.Id, id, locationIds, "location", errors);
            foreach (var id in region.PointOfInterestIds)
                RequireReference(region.Id, id, poiIds, "POI", errors);
        }

        foreach (var location in locations)
        {
            RequireValidId(location.Id, "location", errors);
            RequireKey(location.Id, location.NameKey, "name", errors);
            RequireKey(location.Id, location.DescriptionKey, "description", errors);
            RequireReference(location.Id, location.RegionId, regionIds, "region", errors);
            ValidateReferences(location.Id, location.PointOfInterestIds, poiIds, "POI", errors);
            ValidateBoundsFreeSlots(location.Id, location, errors);
        }

        foreach (var poi in pointsOfInterest)
        {
            RequireKey(poi.Id, poi.NameKey, "name", errors);
            RequireKey(poi.Id, poi.DescriptionKey, "description", errors);
            RequireReference(poi.Id, poi.RegionId, regionIds, "region", errors);
            if (poi.LocationId is { } locationId)
                RequireReference(poi.Id, locationId, locationIds, "location", errors);
        }

        foreach (var road in roads)
        {
            RequireValidId(road.Id, "road", errors);
            RequireKey(road.Id, road.NameKey, "name", errors);
            RequireReference(road.Id, road.RegionId, regionIds, "region", errors);
            if (road.Waypoints is null || road.Waypoints.Count < 2)
                errors.Add($"Road {road.Id} must contain at least two waypoints.");
            ValidateReferences(road.Id, road.ConnectedLocationIds, locationIds, "location", errors);
            ValidateReferences(road.Id, road.ConnectedRegionIds, regionIds, "region", errors);
        }

        return errors;
    }

    private static void ValidateIds(IEnumerable<WorldId> ids, string type, HashSet<WorldId> globalIds, List<string> errors)
    {
        foreach (var id in ids)
        {
            RequireValidId(id, type, errors);
            if (!id.IsValid) continue;
            if (!globalIds.Add(id)) errors.Add($"Duplicate global world ID: {id}.");
        }
    }

    private static void RequireValidId(WorldId id, string type, List<string> errors)
    {
        if (!id.IsValid || !Regex.IsMatch(id.Value, @"^[A-Za-z][A-Za-z0-9_.-]*$")) errors.Add($"Invalid {type} ID: '{id}'.");
    }

    private static void RequireKey(WorldId ownerId, LocalizedTextKey key, string field, List<string> errors)
    {
        if (!key.IsValid) errors.Add($"Object {ownerId} has an invalid localized {field} key.");
    }

    private static void RequireReference(WorldId ownerId, WorldId referenceId, HashSet<WorldId> validIds, string type, List<string> errors)
    {
        if (!validIds.Contains(referenceId)) errors.Add($"Object {ownerId} references missing {type} {referenceId}.");
    }

    private static void ValidateReferences(WorldId ownerId, IEnumerable<WorldId> references, HashSet<WorldId> validIds, string type, List<string> errors)
    {
        foreach (var id in references) RequireReference(ownerId, id, validIds, type, errors);
    }

    private static void ValidateBoundsFreeSlots(WorldId locationId, WorldLocation location, List<string> errors)
    {
        // Spawn/quest slots are intentionally coordinate-only structural extension points.
        if (location.NpcSpawnSlots is null || location.QuestPointSlots is null)
            errors.Add($"Location {locationId} contains null future integration slots.");
    }
}
