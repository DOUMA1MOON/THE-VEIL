using Game.World.Core;
using Game.World.Locations;
using Game.World.PointsOfInterest;
using Game.World.Regions;
using Game.World.Roads;

namespace Game.World.WorldData;

public sealed record WorldDefinition(
    IReadOnlyList<WorldRegion> Regions,
    IReadOnlyList<WorldLocation> Locations,
    IReadOnlyList<WorldPointOfInterest> PointsOfInterest,
    IReadOnlyList<WorldRoad> Roads);
