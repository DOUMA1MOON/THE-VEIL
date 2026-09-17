using Game.World.Core;

namespace Game.World.Locations;

public class WorldLocation
{
    public WorldId Id { get; init; }
    public LocalizedTextKey NameKey { get; init; }
    public LocalizedTextKey DescriptionKey { get; init; }
    public virtual LocationType Type { get; init; }
    public WorldCoordinate Position { get; init; }
    public WorldId RegionId { get; init; }
    public WorldObjectState State { get; init; } = WorldObjectState.Normal;
    public TerritoryAvailability Availability { get; init; } = TerritoryAvailability.Available;
    public IReadOnlyList<WorldId> PointOfInterestIds { get; init; } = [];
    public IReadOnlyList<WorldCoordinate> NpcSpawnSlots { get; init; } = [];
    public IReadOnlyList<WorldCoordinate> QuestPointSlots { get; init; } = [];
    public IReadOnlyList<WorldId> EntranceIds { get; init; } = [];
    public IReadOnlyList<WorldId> ExitIds { get; init; } = [];
}
