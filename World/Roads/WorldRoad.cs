using Game.World.Core;

namespace Game.World.Roads;

public sealed record WorldRoad(
    WorldId Id,
    LocalizedTextKey NameKey,
    RoadType Type,
    WorldId RegionId,
    IReadOnlyList<WorldCoordinate> Waypoints,
    IReadOnlyList<WorldId> ConnectedLocationIds,
    IReadOnlyList<WorldId> ConnectedRegionIds,
    bool Traversable = true);
