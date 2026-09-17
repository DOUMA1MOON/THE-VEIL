using Game.World.Core;

namespace Game.Combat.HitDetection;

public interface IHitQueryProvider
{
    bool Raycast(WorldCoordinate origin, WorldCoordinate direction, float maxDistance, out HitResult result);
    bool SphereCast(WorldCoordinate origin, float radius, WorldCoordinate direction, float maxDistance, out HitResult result);
    bool ProjectileCast(WorldCoordinate origin, WorldCoordinate direction, float maxDistance, float speed, out HitResult result);
    bool HasLineOfSight(WorldCoordinate from, WorldCoordinate to);
}
