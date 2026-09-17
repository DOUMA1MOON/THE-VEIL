using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Attack;
public enum AttackType { Light, Heavy, Special, Fist, Kick, Block, Counter, Dodge, Grapple, Push, Ranged, Weapon }
public sealed record AttackData(
    string AttackId, AttackType AttackType, Damage.DamageType DamageType,
    float BaseDamage, float StaminaCost, float Range, float Duration, float Cooldown,
    float CriticalChance, float CriticalMultiplier, string? AnimationId = null,
    string? AudioId = null, string? EffectId = null, float AttackMultiplier = 1f);
