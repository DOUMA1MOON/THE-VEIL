using System;
using Game.Characters.Core;
using Game.Characters.Data;
using Game.Characters.Movement;
using Game.NPC.Core;
using Game.NPC.Interfaces;

namespace Game.NPC.Navigation;

public sealed class NPCNavigationAgent
{
    private readonly NPCController _npc;
    private readonly CharacterMovementController _movement;
    private readonly INPCNavigationProvider _navigation;
    private readonly INPCWorldProvider? _world;
    private NPCRoute? _route;
    private int _waypointIndex;

    public bool IsRouting => _route is not null;
    public string? DestinationId => _route?.DestinationId;
    public event Action<string>? DestinationReached;
    public event Action? RouteCancelled;

    public NPCNavigationAgent(NPCController npc, CharacterMovementController movement, INPCNavigationProvider navigation, INPCWorldProvider? world = null)
    {
        _npc = npc ?? throw new ArgumentNullException(nameof(npc));
        _movement = movement ?? throw new ArgumentNullException(nameof(movement));
        _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
        _world = world;
    }

    public bool TryBeginRoute(string destinationId)
    {
        if (string.IsNullOrWhiteSpace(destinationId)) return false;
        if (!_navigation.TryGetRoute(destinationId, out var route) || route.Waypoints.Count == 0) return false;
        if (!_npc.SetState(NPCState.Walking)) return false;
        _route = route;
        _waypointIndex = 0;
        return true;
    }

    public bool Tick(float deltaTime)
    {
        if (deltaTime <= 0f || _route is null) return false;
        var target = _route.Waypoints[_waypointIndex];
        var t = _npc.Character.Transform;
        var dx = target.X - t.X;
        var dz = target.Z - t.Z;
        var len = MathF.Sqrt(dx * dx + dz * dz);

        if (len <= 0.35f)
        {
            _waypointIndex++;
            if (_waypointIndex >= _route.Waypoints.Count)
            {
                var destination = _route.DestinationId;
                StopMovement();
                _route = null;
                _waypointIndex = 0;
                if (_world is not null && _world.TryResolveDestination(destination, out var anchor)) _npc.SyncWorldAnchor(anchor);
                _npc.CompleteNavigation(destination);
                DestinationReached?.Invoke(destination);
                return false;
            }
            target = _route.Waypoints[_waypointIndex];
            dx = target.X - t.X;
            dz = target.Z - t.Z;
            len = MathF.Sqrt(dx * dx + dz * dz);
        }

        if (len <= 0.001f) return true;
        _movement.SetMoveInput(dx / len, dz / len);
        var run = _npc.State is NPCState.Running or NPCState.Fleeing;
        _movement.SetRunRequested(run);
        _movement.SetSprintRequested(false);
        _movement.Tick(deltaTime);
        return true;
    }

    public void CancelRoute()
    {
        if (_route is null) return;
        StopMovement();
        _route = null;
        _waypointIndex = 0;
        if (_npc.State == NPCState.Walking) _npc.SetState(NPCState.Idle);
        RouteCancelled?.Invoke();
    }

    public void SetMovementIntent(float forward, float right, bool run = false)
    {
        _movement.SetMoveInput(forward, right);
        _movement.SetRunRequested(run);
        _movement.SetSprintRequested(false);
    }

    private void StopMovement()
    {
        _movement.SetMoveInput(0f, 0f);
        _movement.SetRunRequested(false);
        _movement.SetSprintRequested(false);
    }
}
