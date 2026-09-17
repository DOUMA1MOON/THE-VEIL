using System;
using Game.Combat.Core;
using Game.Combat.Data;
using Game.Combat.Damage;
using Game.Combat.Events;
using Game.Combat.HitDetection;
using Game.Combat.Interfaces;
using Game.Combat.Integration;
using Game.Combat.Weapons;
using Game.World.Core;

namespace Game.Combat.Attack;

public sealed class AttackSystem
{
    private readonly CombatManager _manager;
    private readonly CombatValidation _validation;
    private readonly ICombatStaminaProviderResolver? _staminaResolver;
    private readonly DamageSystem _damage;
    private readonly HitDetectionSystem _hits;
    private readonly WeaponSystem _weapons;
    private readonly ICombatWorldProvider _world;
    private readonly CombatEventBus _events;
    private readonly ICombatCriticalHitResolver _critical;
    private readonly ICombatThreatProvider? _threat;
    private readonly ICombatAmmoMutator? _ammo;

    public AttackSystem(CombatManager manager, CombatValidation validation, DamageSystem damage, HitDetectionSystem hits,
        WeaponSystem weapons, ICombatWorldProvider world, ICombatStaminaProviderResolver? staminaResolver = null,
        ICombatCriticalHitResolver? critical = null, ICombatStoryRules? story = null,
        INexusCombatRules? nexus = null, ICombatThreatProvider? threat = null, ICombatAmmoMutator? ammo = null)
    {
        _manager = manager ?? throw new ArgumentNullException(nameof(manager)); _validation = validation ?? throw new ArgumentNullException(nameof(validation));
        _damage = damage ?? throw new ArgumentNullException(nameof(damage)); _hits = hits ?? throw new ArgumentNullException(nameof(hits));
        _weapons = weapons ?? throw new ArgumentNullException(nameof(weapons)); _world = world ?? throw new ArgumentNullException(nameof(world));
        _staminaResolver = staminaResolver; _events = manager.Events; _critical = critical ?? new CriticalHitResolver(); _manager.SetStoryRules(story); _threat = threat; _ammo = ammo;
    }

    public AttackResult Execute(AttackRequest request, CombatStats? attackerStats = null, float statusModifier = 1f)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));
        attackerStats ??= new CombatStats(); attackerStats.Clamp();
        var now = CombatClock.ResolveTimestamp(request.Timestamp);
        if (string.IsNullOrWhiteSpace(request.TargetId)) return Reject(request, "target_required", now);
        if (!_manager.TryGet(request.AttackerId, out var controller)) return Reject(request, "attacker_not_registered", now);
        if (controller.StateMachine.CurrentState is CombatState.Dead or CombatState.Disabled) return Reject(request, "attacker_disabled", now);

        var attack = request.Attack;
        var weaponId = request.WeaponId;
        WeaponData? weaponDefinition = null;
        if (attack.AttackType is AttackType.Weapon or AttackType.Ranged)
        {
            if (!_weapons.TryGet(request.AttackerId, weaponId, out var weapon)) return Reject(request, "weapon_unavailable", now);
            weaponDefinition = weapon; weaponId = weapon.WeaponId;
            attack = attack with { BaseDamage = weapon.Damage, Range = weapon.Range, CriticalChance = Math.Clamp(attack.CriticalChance + weapon.CriticalChance, 0f, 1f) };
            var cooldown = MathF.Max(attack.Cooldown, weapon.RateOfFire > 0f ? 1f / weapon.RateOfFire : 0f);
            if (!_weapons.CanFire(request.AttackerId, weaponId, now, cooldown)) return Reject(request, "weapon_cooldown", now);
            if (weapon.MagazineSize > 0)
            {
                if (_ammo is null) return Reject(request, "ammo_provider_required", now);
                var ammoCount = _weapons.GetAmmo(request.AttackerId, weaponId);
                if (ammoCount <= 0) return Reject(request, "out_of_ammo", now);
            }
        }

        var effectiveRequest = request with { Attack = attack, WeaponId = weaponId, Timestamp = now };
        if (!_validation.Validate(effectiveRequest, out var reason)) return Reject(effectiveRequest, reason, now);
        if (!_world.TryGetPosition(request.AttackerId, out var origin) || !_world.TryGetPosition(request.TargetId, out var target)) return Reject(effectiveRequest, "position_unavailable", now);
        var distance = _world.GetDistance(origin, target);
        if (distance > attack.Range || distance > _validation.Rules.MaxTargetDistance) return Reject(effectiveRequest, "out_of_range", now);

        var direction = new WorldCoordinate(target.X - origin.X, target.Y - origin.Y, target.Z - origin.Z);
        var preliminaryDamage = new DamageRequest(request.AttackerId, request.TargetId, attack.BaseDamage, attack.DamageType, target, direction, false, weaponId, attack.AttackId, now, HitZone.Unknown, weaponDefinition?.Penetration ?? 0f);
        if (!_damage.CanApply(preliminaryDamage)) return Reject(effectiveRequest, "damage_receiver_unavailable", now);

        var staminaSpent = false;
        if (attack.StaminaCost > 0f)
        {
            if (_staminaResolver is null || !_staminaResolver.TryGet(request.AttackerId, out var stamina) || !stamina.TrySpend(request.AttackerId, attack.StaminaCost))
                return Reject(effectiveRequest, "insufficient_stamina", now);
            staminaSpent = true;
        }

        var ammoSpent = false;
        if (weaponDefinition is not null && weaponDefinition.MagazineSize > 0)
        {
            if (_ammo is null || !_ammo.TryConsumeAmmo(request.AttackerId, weaponId!, 1))
            {
                RefundStamina(request.AttackerId, attack.StaminaCost, staminaSpent);
                return Reject(effectiveRequest, "ammo_consume_failed", now);
            }
            ammoSpent = true;
        }

        if (!_manager.CanBeginCombat(request.AttackerId) || !_manager.BeginCombat(request.AttackerId, request.TargetId, now))
        {
            RefundAmmo(request.AttackerId, weaponId, ammoSpent);
            RefundStamina(request.AttackerId, attack.StaminaCost, staminaSpent);
            return Reject(effectiveRequest, "combat_start_failed", now);
        }
        if (!controller.SetState(CombatState.PreparingAttack))
        {
            _manager.AbortAttack(request.AttackerId, request.TargetId, now);
            RefundAmmo(request.AttackerId, weaponId, ammoSpent);
            RefundStamina(request.AttackerId, attack.StaminaCost, staminaSpent);
            return Reject(effectiveRequest, "attack_state_failed", now);
        }

        _events.Publish(new(CombatEventType.AttackStarted, request.AttackerId, request.TargetId, AttackId: attack.AttackId, WeaponId: weaponId, Timestamp: now));
        if (weaponId is not null) _weapons.MarkFired(request.AttackerId, weaponId, now);

        var isProjectile = weaponDefinition?.IsProjectile ?? false;
        var hit = _hits.Resolve(origin, direction, attack.Range, request.TargetId, isProjectile ? 0f : _validation.Rules.DefaultMeleeRadius, isProjectile, weaponDefinition?.ProjectileSpeed ?? _validation.Rules.DefaultProjectileSpeed);
        if (!hit.Hit)
        {
            controller.SetState(CombatState.Recovering);
            controller.SetState(controller.InCombat ? CombatState.Combat : CombatState.Idle);
            _events.Publish(new(CombatEventType.AttackMissed, request.AttackerId, request.TargetId, AttackId: attack.AttackId, WeaponId: weaponId, Timestamp: now, Reason: "hit_detection_miss"));
            return new(AttackResultStatus.Accepted, "miss", null, hit);
        }

        if (!controller.EnsureOperationalState(CombatState.Attacking))
        {
            _manager.AbortAttack(request.AttackerId, request.TargetId, now);
            RefundAmmo(request.AttackerId, weaponId, ammoSpent);
            RefundStamina(request.AttackerId, attack.StaminaCost, staminaSpent);
            return Reject(effectiveRequest, "attack_state_failed", now);
        }
        var critical = _critical.Resolve(request.AttackerId, attack.AttackId, now, attack.CriticalChance + attackerStats.CriticalChanceBonus);
        var damage = new DamageRequest(request.AttackerId, request.TargetId, attack.BaseDamage, attack.DamageType, hit.Point, direction, critical, weaponId, attack.AttackId, now, hit.Zone, weaponDefinition?.Penetration ?? 0f);
        var distanceModifier = attack.Range <= 0f ? 1f : Math.Clamp(1f - (distance / attack.Range) * 0.5f, 0f, 1f);
        var hitZoneModifier = hit.Zone switch { HitZone.Head => _validation.Rules.DefaultHeadMultiplier, HitZone.Torso => _validation.Rules.DefaultTorsoMultiplier, HitZone.LeftArm or HitZone.RightArm => _validation.Rules.DefaultArmMultiplier, HitZone.LeftLeg or HitZone.RightLeg => _validation.Rules.DefaultLegMultiplier, _ => 1f };
        if (!_damage.TryApply(damage, attack, attackerStats, _validation.Rules, distanceModifier, statusModifier, hitZoneModifier, out var result))
        {
            _manager.AbortAttack(request.AttackerId, request.TargetId, now);
            RefundAmmo(request.AttackerId, weaponId, ammoSpent);
            RefundStamina(request.AttackerId, attack.StaminaCost, staminaSpent);
            return Reject(effectiveRequest, "damage_apply_failed", now);
        }

        // These transitions are part of the combat state contract. Do not silently ignore a failure.
        // The default state graph permits Attacking -> Recovering -> Combat/Idle. If an external
        // configuration ever violates that contract, keep the authoritative damage result and
        // report the state failure instead of forcing an illegal transition.
        if (controller.StateMachine.CurrentState is not (CombatState.Dead or CombatState.Disabled))
        {
            // Damage is already authoritative at this point. Never report the attack as rejected
            // because of a cosmetic/runtime state transition. The default state graph guarantees
            // these transitions; if an external terminal state arrived concurrently, leave it intact.
            if (controller.SetState(CombatState.Recovering))
            {
                var nextState = controller.InCombat ? CombatState.Combat : CombatState.Idle;
                controller.SetState(nextState);
            }
        }
        _threat?.AddThreat(request.TargetId, request.AttackerId, MathF.Max(1f, result.FinalDamage), now);
        _events.Publish(new(CombatEventType.AttackHit, request.AttackerId, request.TargetId, result.FinalDamage, attack.AttackId, weaponId, now));
        _events.Publish(new(CombatEventType.DamageDealt, request.AttackerId, request.TargetId, result.FinalDamage, attack.AttackId, weaponId, now));
        _events.Publish(new(CombatEventType.DamageReceived, request.AttackerId, request.TargetId, result.FinalDamage, attack.AttackId, weaponId, now, ActorId: request.TargetId));
        if (weaponId is not null) _events.Publish(new(CombatEventType.WeaponUsed, request.AttackerId, request.TargetId, WeaponId: weaponId, AttackId: attack.AttackId, Timestamp: now));
        if (result.Blocked) _events.Publish(new(CombatEventType.Blocked, request.AttackerId, request.TargetId, result.FinalDamage, attack.AttackId, weaponId, now));
        if (result.Dodged) _events.Publish(new(CombatEventType.Dodged, request.AttackerId, request.TargetId, 0f, attack.AttackId, weaponId, now));
        if (result.Parried) _events.Publish(new(CombatEventType.Parried, request.AttackerId, request.TargetId, 0f, attack.AttackId, weaponId, now));
        if (result.KnockedDown) _events.Publish(new(CombatEventType.KnockedDown, request.AttackerId, request.TargetId, result.FinalDamage, attack.AttackId, weaponId, now));
        if (critical) _events.Publish(new(CombatEventType.CriticalHit, request.AttackerId, request.TargetId, result.FinalDamage, attack.AttackId, weaponId, now));

        if (result.Lethal)
        {
            // CombatManager is the single owner of terminal death/encounter events.
            // It reconciles against the authoritative target before emitting anything.
            _manager.ResolveTargetDeath(request.TargetId, request.AttackerId, now);
        }
        return new(AttackResultStatus.Accepted, "hit", result, hit);
    }

    private void RefundAmmo(string entityId, string? weaponId, bool spent)
    {
        if (!spent || string.IsNullOrWhiteSpace(weaponId) || _ammo is null) return;
        if (_ammo is ICombatAmmoRefundProvider refund) refund.TryRefundAmmo(entityId, weaponId!, 1);
    }
    private void RefundStamina(string entityId, float amount, bool spent)
    {
        if (!spent || _staminaResolver is null || amount <= 0f) return;
        if (_staminaResolver.TryGet(entityId, out var stamina) && stamina is ICombatStaminaRefundProvider refund) refund.Refund(entityId, amount);
    }
    private AttackResult Reject(AttackRequest request, string reason, long timestamp)
    { _events.Publish(new(CombatEventType.AttackRejected, request.AttackerId, request.TargetId, AttackId: request.Attack.AttackId, WeaponId: request.WeaponId, Timestamp: timestamp, Reason: reason)); return new(AttackResultStatus.Rejected, reason); }
}
