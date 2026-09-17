using System;
using System.Collections.Generic;
using Game.Combat.Interfaces;
using Game.World.Core;

namespace Game.Combat.Integration;

/// <summary>Adapter over the existing World read API plus engine-owned spatial providers.</summary>
public sealed class WorldIntegration : ICombatWorldProvider, ICombatWorldContextProvider
{
    private readonly IWorldReadService _world;
    private readonly Dictionary<string, ICombatWorldEntityProvider> _entities = new();
    private readonly Func<string, (bool Found, WorldCoordinate Position)>? _legacyPositions;
    private readonly Func<WorldCoordinate, WorldCoordinate, bool>? _lineOfSight;
    private readonly Func<string, string?, string?, bool>? _areaRule;
    private readonly Func<string, (string? RegionId, string? LocationId)>? _legacyContext;
    private readonly ICombatEnvironmentProvider? _environment;

    public WorldIntegration(IWorldReadService world,
        Func<string, (bool Found, WorldCoordinate Position)>? positions = null,
        Func<WorldCoordinate, WorldCoordinate, bool>? lineOfSight = null,
        Func<string, string?, string?, bool>? areaRule = null,
        Func<string, (string? RegionId, string? LocationId)>? context = null,
        ICombatEnvironmentProvider? environment = null)
    {
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _legacyPositions = positions; _lineOfSight = lineOfSight; _areaRule = areaRule; _legacyContext = context; _environment = environment;
    }

    public void RegisterEntity(ICombatWorldEntityProvider entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        if (string.IsNullOrWhiteSpace(entity.EntityId)) throw new ArgumentException("Entity ID is required.", nameof(entity));
        if (_entities.TryGetValue(entity.EntityId, out var existing))
        {
            if (ReferenceEquals(existing, entity)) return;
            throw new InvalidOperationException($"World entity '{entity.EntityId}' is already registered. Unregister it before replacing the binding.");
        }
        _entities.Add(entity.EntityId, entity);
    }
    public bool UnregisterEntity(string entityId) => _entities.Remove(entityId);

    public bool TryGetPosition(string entityId, out WorldCoordinate position)
    {
        if (_entities.TryGetValue(entityId, out var entity)) { position = entity.Position; return true; }
        if (_legacyPositions is not null) { var r = _legacyPositions(entityId); position = r.Position; return r.Found; }
        position = WorldCoordinate.Zero; return false;
    }

    public bool HasLineOfSight(WorldCoordinate from, WorldCoordinate to)
        => (_lineOfSight?.Invoke(from, to) ?? true) && !(_environment?.IsObstacleBetween(from, to) ?? false);

    public bool TryGetContext(string entityId, out string? regionId, out string? locationId)
    {
        if (_entities.TryGetValue(entityId, out var entity)) { regionId = entity.RegionId; locationId = entity.LocationId; return true; }
        if (_legacyContext is null) { regionId = null; locationId = null; return false; }
        var c = _legacyContext(entityId); regionId = c.RegionId; locationId = c.LocationId; return true;
    }

    public bool IsCombatAllowed(string entityId, string? regionId, string? locationId)
    {
        if (!ValidateWorldReferences(regionId, locationId)) return false;
        if (_areaRule is not null && !_areaRule(entityId, regionId, locationId)) return false;
        if (_environment is not null && !_environment.IsCombatZoneAllowed(entityId, regionId, locationId)) return false;
        return true;
    }

    private bool ValidateWorldReferences(string? regionId, string? locationId)
    {
        if (!string.IsNullOrWhiteSpace(regionId) && !_world.TryGetRegion(WorldId.Create(regionId), out _)) return false;
        if (!string.IsNullOrWhiteSpace(locationId) && !_world.TryGetLocation(WorldId.Create(locationId), out _)) return false;
        return true;
    }

    public float GetDistance(WorldCoordinate a, WorldCoordinate b)
    {
        var dx = a.X - b.X; var dy = a.Y - b.Y; var dz = a.Z - b.Z;
        return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }
}
