using Game.World.Core;

namespace Game.World.Regions;

public sealed record WorldRegion(
    WorldId Id,
    LocalizedTextKey NameKey,
    LocalizedTextKey DescriptionKey,
    WorldBounds Bounds,
    WorldTerrainType TerrainType,
    string ClimateKey,
    IReadOnlyList<WorldId> LocationIds,
    IReadOnlyList<WorldId> PointOfInterestIds,
    TerritoryAvailability Availability = TerritoryAvailability.Available,
    WorldObjectState State = WorldObjectState.Normal);
