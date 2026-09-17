using Game.Combat.Interfaces;
using Game.World.Core;

namespace Game.Combat.HitDetection;

public sealed class HitDetectionSystem
{
    private readonly IHitQueryProvider? _query;
    private readonly ICombatWorldProvider? _world;
    public HitDetectionSystem(IHitQueryProvider? query = null, ICombatWorldProvider? world = null) { _query = query; _world = world; }

    public HitResult Resolve(WorldCoordinate origin, WorldCoordinate direction, float range, string? expectedTargetId = null, float radius = 0f, bool projectile = false, float projectileSpeed = 0f)
    {
        if (_query is null) return Miss(origin);
        HitResult hit;
        bool found;
        if (projectile) found = _query.ProjectileCast(origin, direction, range, projectileSpeed, out hit);
        else if (radius > 0f) found = _query.SphereCast(origin, radius, direction, range, out hit);
        else found = _query.Raycast(origin, direction, range, out hit);
        if (!found) return Miss(origin);
        if (expectedTargetId is not null && hit.TargetId != expectedTargetId) return Miss(origin);
        return hit with { LineOfSight = _world?.HasLineOfSight(origin, hit.Point) ?? hit.LineOfSight };
    }

    public HitResult ResolveMelee(WorldCoordinate origin, WorldCoordinate direction, float range, float radius, string? expectedTargetId = null)
        => Resolve(origin, direction, range, expectedTargetId, radius);

    public HitResult ResolveProjectile(WorldCoordinate origin, WorldCoordinate direction, float range, float speed, string? expectedTargetId = null)
        => Resolve(origin, direction, range, expectedTargetId, projectile: true, projectileSpeed: speed);

    private static HitResult Miss(WorldCoordinate origin) => new(false, null, HitZone.Unknown, origin, 0f, false);
}
