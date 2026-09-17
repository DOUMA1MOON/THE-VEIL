using Game.World.Core;

namespace Game.Combat.Interfaces;

public interface ICombatWorldProvider
{
    bool TryGetPosition(string entityId, out WorldCoordinate position);
    bool HasLineOfSight(WorldCoordinate from, WorldCoordinate to);
    bool IsCombatAllowed(string entityId, string? regionId, string? locationId);
    float GetDistance(WorldCoordinate a, WorldCoordinate b);
}

public interface ICombatEnvironmentProvider
{
    bool IsObstacleBetween(WorldCoordinate from, WorldCoordinate to);
    bool IsCombatZoneAllowed(string entityId, string? regionId, string? locationId);
}
