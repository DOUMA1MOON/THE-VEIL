using System;
using System.Collections.Generic;
using System.Linq;
using Game.Combat.Core;
using Game.Combat.Interfaces;

namespace Game.Combat.Targeting;

public sealed class TargetSystem
{
    private readonly ITargetQueryProvider _query;
    private readonly ICombatWorldProvider _world;
    private readonly ICombatFactionProvider? _factions;
    private readonly ICombatThreatProvider? _threat;
    private readonly ICombatTargetLookup? _targets;
    private readonly ICombatTargetStateProvider? _states;
    private readonly ICombatTargetPolicyProvider? _policy;
    public TargetSystem(ITargetQueryProvider query, ICombatWorldProvider world, ICombatFactionProvider? factions = null, ICombatThreatProvider? threat = null, ICombatTargetLookup? targets = null, ICombatTargetStateProvider? states = null, ICombatTargetPolicyProvider? policy = null)
    { _query = query ?? throw new ArgumentNullException(nameof(query)); _world = world ?? throw new ArgumentNullException(nameof(world)); _factions = factions; _threat = threat; _targets = targets; _states = states; _policy = policy; }

    public IReadOnlyList<TargetData> Find(string sourceId, float radius, bool visibleOnly = false, bool hostileOnly = false, long timestamp = 0)
    {
        timestamp = CombatClock.ResolveTimestamp(timestamp);
        if (!_world.TryGetPosition(sourceId, out var origin)) return Array.Empty<TargetData>();
        var list = new List<TargetData>();
        var sourceFaction = _factions?.GetFactionId(sourceId);
        foreach (var id in _query.Query(origin, MathF.Max(0f, radius)).Distinct())
        {
            if (id == sourceId || !_world.TryGetPosition(id, out var pos)) continue;
            var distance = _world.GetDistance(origin, pos);
            var visible = _world.HasLineOfSight(origin, pos);
            var targetFaction = _factions?.GetFactionId(id);
            var hasFaction = sourceFaction is not null && targetFaction is not null;
            var friendly = hasFaction && (_factions?.IsFriendly(sourceId, id) ?? false);
            var hostile = hasFaction && (_factions?.IsHostile(sourceId, id) ?? false);
            var threat = _threat?.GetThreat(sourceId, id, timestamp) ?? 0f;
            var alive = true; var state = CombatState.Idle;
            if (_targets is not null)
            {
                if (!_targets.TryGetTarget(id, out var target)) continue;
                alive = target.IsAlive;
            }
            if (_states is not null && !_states.TryGetCombatState(id, out state)) continue;
            if (_policy is not null && !_policy.CanSelectTarget(sourceId, id)) continue;
            if (hostileOnly && !hostile || visibleOnly && !visible || !alive || state is CombatState.Dead or CombatState.Disabled) continue;
            list.Add(new(id, distance, visible, friendly, hostile, threat, alive, state));
        }
        return list.OrderByDescending(x => x.Hostile).ThenByDescending(x => x.Threat).ThenBy(x => x.Distance).ToArray();
    }

    public TargetData? SelectBest(string sourceId, float radius, bool hostileOnly = true, long timestamp = 0)
        => Find(sourceId, radius, visibleOnly: true, hostileOnly: hostileOnly, timestamp).FirstOrDefault();
}
