using Game.World.Core;

namespace Game.World.PointsOfInterest;

public sealed record WorldPointOfInterest(
    WorldId Id,
    LocalizedTextKey NameKey,
    LocalizedTextKey DescriptionKey,
    PointOfInterestType Type,
    WorldId RegionId,
    WorldId? LocationId,
    WorldCoordinate Position,
    WorldObjectState State = WorldObjectState.Normal,
    TerritoryAvailability Availability = TerritoryAvailability.Available);
