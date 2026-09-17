using Game.World.Core;
using Game.World.Locations;
using Game.World.PointsOfInterest;
using Game.World.Regions;

namespace Game.World.WorldData;

public sealed class WorldRegistry : IWorldReadService
{
    private readonly IReadOnlyDictionary<WorldId, WorldRegion> _regions;
    private readonly IReadOnlyDictionary<WorldId, WorldLocation> _locations;
    private readonly IReadOnlyDictionary<WorldId, WorldPointOfInterest> _pointsOfInterest;
    private readonly IReadOnlyDictionary<WorldId, Roads.WorldRoad> _roads;

    public WorldRegistry(WorldDefinition definition)
    {
        var errors = WorldDataValidator.Validate(definition);
        if (errors.Count > 0)
            throw new ArgumentException("World definition is invalid: " + string.Join(" | ", errors), nameof(definition));

        _regions = Index(definition.Regions, x => x.Id);
        _locations = Index(definition.Locations, x => x.Id);
        _pointsOfInterest = Index(definition.PointsOfInterest, x => x.Id);
        _roads = Index(definition.Roads, x => x.Id);
    }

    public bool TryGetRegion(WorldId regionId, out WorldRegion region) => _regions.TryGetValue(regionId, out region!);
    public bool TryGetLocation(WorldId locationId, out WorldLocation location) => _locations.TryGetValue(locationId, out location!);
    public bool TryGetPointOfInterest(WorldId poiId, out WorldPointOfInterest pointOfInterest) => _pointsOfInterest.TryGetValue(poiId, out pointOfInterest!);
    public bool TryGetRoad(WorldId roadId, out Roads.WorldRoad road) => _roads.TryGetValue(roadId, out road!);

    private static IReadOnlyDictionary<WorldId, T> Index<T>(IEnumerable<T> items, Func<T, WorldId> idSelector)
        => items.ToDictionary(idSelector);
}
