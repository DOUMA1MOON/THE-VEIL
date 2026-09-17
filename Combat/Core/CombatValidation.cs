using System;
using Game.Combat.Attack;
using Game.Combat.Data;
using Game.Combat.Interfaces;
using Game.Combat.Integration;

namespace Game.Combat.Core;

public sealed class CombatValidation
{
    private readonly CombatRules _rules;
    private readonly ICombatWorldProvider _world;
    private readonly ICombatFactionProvider? _factions;
    private readonly ICombatAttackPermissionProvider? _permissions;
    private readonly ICombatStoryRules? _story;
    private readonly ICombatTargetLookup? _targets;
    private readonly INexusCombatRules? _nexus;
    private readonly ICombatAreaRuleProvider? _areaRules;
    private readonly ICombatTargetPolicyProvider? _targetPolicy;

    public CombatValidation(CombatRules rules, ICombatWorldProvider world, ICombatFactionProvider? factions = null,
        ICombatAttackPermissionProvider? permissions = null, ICombatStoryRules? story = null, INexusCombatRules? nexus = null, ICombatTargetLookup? targets = null, ICombatAreaRuleProvider? areaRules = null, ICombatTargetPolicyProvider? targetPolicy = null)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _factions = factions;
        _permissions = permissions;
        _targets = targets;
        _story = story;
        _nexus = nexus; _areaRules = areaRules; _targetPolicy = targetPolicy;
    }

    public CombatRules Rules => _rules;

    public bool Validate(AttackRequest request, out string reason)
    {
        reason = string.Empty;
        if (string.IsNullOrWhiteSpace(request.AttackerId)) { reason = "invalid_attacker"; return false; }
        if (string.IsNullOrWhiteSpace(request.TargetId)) { reason = "target_required"; return false; }
        if (request.AttackerId == request.TargetId) { reason = "self_target"; return false; }
        if (_targets is not null)
        {
            if (!_targets.TryGetTarget(request.AttackerId, out var attackerTarget)) { reason = "attacker_not_registered"; return false; }
            if (!attackerTarget.IsAlive) { reason = "attacker_dead"; return false; }
        }
        if (request.Attack.BaseDamage < 0f || request.Attack.Range < 0f || request.Attack.StaminaCost < 0f) { reason = "invalid_attack_data"; return false; }
        if (_story?.IsCombatAllowed(request.AttackerId) == false || _story?.IsCombatAllowed(request.TargetId) == false) { reason = "story_combat_restricted"; return false; }
        if (_nexus?.IsCombatRestricted(request.AttackerId) == true || _nexus?.IsCombatRestricted(request.TargetId) == true) { reason = "nexus_combat_restricted"; return false; }
        if (_permissions?.CanAttack(request.AttackerId, request.TargetId) == false) { reason = "attack_not_permitted"; return false; }
        if (_targetPolicy?.CanSelectTarget(request.AttackerId, request.TargetId) == false) { reason = "target_policy_restricted"; return false; }
        if (_targets is not null)
        {
            if (!_targets.TryGetTarget(request.TargetId, out var targetState)) { reason = "target_not_registered"; return false; }
            if (!targetState.IsAlive && !_rules.AllowDeadTargets) { reason = "target_dead"; return false; }
        }
        if (_targets is ICombatTargetStateProvider stateLookup && stateLookup.TryGetCombatState(request.TargetId, out var targetCombatState) && targetCombatState is CombatState.Dead or CombatState.Disabled) { reason = "target_unavailable"; return false; }
        if (!_world.TryGetPosition(request.AttackerId, out var attacker) || !_world.TryGetPosition(request.TargetId, out var targetPosition)) { reason = "position_unavailable"; return false; }
        var distance = _world.GetDistance(attacker, targetPosition);
        if (distance > request.Attack.Range || distance > _rules.MaxTargetDistance) { reason = "out_of_range"; return false; }
        if (!_world.HasLineOfSight(attacker, targetPosition) && (request.Attack.AttackType is AttackType.Ranged or AttackType.Weapon)) { reason = "line_of_sight"; return false; }
        if (!_rules.AllowFriendlyFire && (_factions?.IsFriendly(request.AttackerId, request.TargetId) ?? false)) { reason = "friendly_target"; return false; }
        var regionId = (string?)null; var locationId = (string?)null;
        if (_world is ICombatWorldContextProvider context && !context.TryGetContext(request.AttackerId, out regionId, out locationId)) { reason = "world_context_unavailable"; return false; }
        if (!_world.IsCombatAllowed(request.AttackerId, regionId, locationId) && !_rules.AllowCombatInRestrictedAreas) { reason = "combat_restricted"; return false; }
        if (_areaRules is not null && !_areaRules.IsCombatAllowed(request.AttackerId, regionId, locationId) && !_rules.AllowCombatInRestrictedAreas) { reason = "area_restricted"; return false; }
        if (_nexus?.IsInvulnerable(request.AttackerId) == true) { reason = "attacker_invulnerable"; return false; }
        if (_nexus?.IsInvulnerable(request.TargetId) == true) { reason = "target_invulnerable"; return false; }
        if (_story?.IsInvulnerable(request.TargetId) == true) { reason = "target_invulnerable"; return false; }
        return true;
    }
}
