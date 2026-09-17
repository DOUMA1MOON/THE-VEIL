namespace Game.Combat.Interfaces;

/// <summary>Provides spatial and World metadata from an existing Character/NPC entity. Combat does not own position data.</summary>
public interface ICombatWorldEntityProvider
{
    string EntityId { get; }
    Game.World.Core.WorldCoordinate Position { get; }
    string RegionId { get; }
    string LocationId { get; }
    string? PointOfInterestId { get; }
}
