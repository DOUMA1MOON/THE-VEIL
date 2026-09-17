using System;
using System.Collections.Generic;
using Game.Combat.HitDetection;
using Game.Combat.Interfaces;
using Game.World.Core;

namespace Game.Combat.Weapons;

public sealed record class ProjectileRuntime
{
    public string ProjectileId { get; set; }
    public string SourceId { get; set; }
    public string WeaponId { get; set; }
    public WorldCoordinate Position { get; set; }
    public WorldCoordinate Direction { get; set; }
    public float Speed { get; set; }
    public float RemainingRange { get; set; }
    public float Penetration { get; set; }

    public ProjectileRuntime(string projectileId, string sourceId, string weaponId, WorldCoordinate position, WorldCoordinate direction, float speed, float remainingRange, float penetration)
    {
        ProjectileId = projectileId; SourceId = sourceId; WeaponId = weaponId; Position = position; Direction = direction; Speed = speed; RemainingRange = remainingRange; Penetration = penetration;
    }

    public void Reset()
    {
        ProjectileId = string.Empty;
        SourceId = string.Empty;
        WeaponId = string.Empty;
        Position = WorldCoordinate.Zero;
        Direction = WorldCoordinate.Zero;
        Speed = 0f;
        RemainingRange = 0f;
        Penetration = 0f;
    }
}

/// <summary>Engine-neutral projectile lifecycle. Physics/rendering and object ownership stay outside Combat.</summary>
public sealed class ProjectileSystem
{
    private readonly Dictionary<string, ProjectileRuntime> _active = new();
    private readonly ICombatObjectPool<ProjectileRuntime>? _pool;
    private readonly IHitQueryProvider _collision;
    public ProjectileSystem(IHitQueryProvider collision, ICombatObjectPool<ProjectileRuntime>? pool = null)
    { _collision = collision ?? throw new ArgumentNullException(nameof(collision)); _pool = pool; }
    public IReadOnlyCollection<ProjectileRuntime> Active => _active.Values;
    public bool Spawn(ProjectileRuntime projectile)
    {
        if (projectile is null || string.IsNullOrWhiteSpace(projectile.ProjectileId) || string.IsNullOrWhiteSpace(projectile.SourceId) || projectile.Speed <= 0f || !float.IsFinite(projectile.Speed) || projectile.RemainingRange <= 0f || !float.IsFinite(projectile.RemainingRange) || _active.ContainsKey(projectile.ProjectileId)) return false;
        _active.Add(projectile.ProjectileId, projectile); return true;
    }

    public bool SpawnPooled(string projectileId, string sourceId, string weaponId, WorldCoordinate position, WorldCoordinate direction, float speed, float remainingRange, float penetration)
    {
        if (_pool is null) return false;
        var projectile = _pool.Rent();
        if (projectile is null) return false;
        projectile.Reset();
        projectile.ProjectileId = projectileId;
        projectile.SourceId = sourceId;
        projectile.WeaponId = weaponId;
        projectile.Position = position;
        projectile.Direction = direction;
        projectile.Speed = speed;
        projectile.RemainingRange = remainingRange;
        projectile.Penetration = penetration;
        if (Spawn(projectile)) return true;
        _pool.Return(projectile);
        return false;
    }
    public bool Step(string projectileId, float deltaSeconds, out HitResult hit)
    {
        hit = default!;
        if (!_active.TryGetValue(projectileId, out var p) || !float.IsFinite(deltaSeconds) || deltaSeconds <= 0f) return false;
        var travel = MathF.Min(p.Speed * deltaSeconds, p.RemainingRange);
        var direction = p.Direction;
        var projectileSpeed = MathF.Max(0f, p.Speed);
        _collision.ProjectileCast(p.Position, direction, travel, projectileSpeed, out hit);
        if (hit.Hit || travel >= p.RemainingRange)
        { _active.Remove(projectileId); ReturnToPool(p); }
        else
        { p.Position = new WorldCoordinate(p.Position.X + direction.X * travel, p.Position.Y + direction.Y * travel, p.Position.Z + direction.Z * travel); p.RemainingRange -= travel; }
        return true;
    }
    public bool Despawn(string projectileId)
    { if (!_active.Remove(projectileId, out var projectile)) return false; ReturnToPool(projectile); return true; }
    public void Clear()
    {
        if (_active.Count == 0) return;
        var projectiles = new List<ProjectileRuntime>(_active.Values);
        _active.Clear();
        foreach (var projectile in projectiles) ReturnToPool(projectile);
    }

    private void ReturnToPool(ProjectileRuntime projectile)
    {
        if (_pool is null) return;
        _pool.Return(projectile);
        projectile.Reset();
    }
}
