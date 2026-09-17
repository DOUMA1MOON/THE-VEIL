using Game.World.Core;

namespace Game.Combat.HitDetection;

public sealed record HitResult(
    bool Hit,
    string? TargetId,
    HitZone Zone,
    WorldCoordinate Point,
    float Distance,
    bool LineOfSight,
    string? ColliderId = null,
    float SurfaceNormalX = 0f,
    float SurfaceNormalY = 0f,
    float SurfaceNormalZ = 0f);
