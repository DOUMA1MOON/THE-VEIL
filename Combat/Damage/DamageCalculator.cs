using System;
using Game.Combat.Attack;
using Game.Combat.Data;
using Game.Combat.Defense;
using Game.Combat.HitDetection;

namespace Game.Combat.Damage;

public static class DamageCalculator
{
    public static DamageResult Calculate(
        DamageRequest request,
        AttackData attack,
        DefenseResult defense,
        CombatStats attackerStats,
        CombatRules rules,
        float distanceModifier = 1f,
        float statusModifier = 1f,
        float hitZoneModifier = 1f)
    {
        attackerStats.Clamp();
        var criticalBase = attack.CriticalMultiplier > 0f ? attack.CriticalMultiplier : rules.DefaultCriticalMultiplier;
        var criticalMultiplier = request.Critical ? criticalBase + attackerStats.CriticalMultiplierBonus : 1f;
        var attackMultiplier = MathF.Max(0f, attack.AttackMultiplier * attackerStats.AttackMultiplier);
        var raw = MathF.Max(0f, attack.BaseDamage) * attackMultiplier * MathF.Max(0f, criticalMultiplier);
        var afterFlat = MathF.Max(0f, raw - defense.FlatAbsorption);
        var value = afterFlat * Math.Clamp(defense.DamageModifier, 0f, 1f)
                    * Math.Clamp(distanceModifier, 0f, 1f)
                    * MathF.Max(0f, statusModifier)
                    * MathF.Max(0f, hitZoneModifier)
                    ;
        if (defense.Dodged || defense.Parried) value = 0f;
        if (defense.Blocked && !defense.Dodged && !defense.Parried) value = MathF.Max(0f, value);
        if (value > 0f && rules.MinimumDamage > 0f) value = MathF.Max(rules.MinimumDamage, value);
        var lethal = value > 0f && defense.IsLethal;
        var knockedDown = defense.KnockdownThreshold > 0f && value >= defense.KnockdownThreshold && !lethal;
        return new DamageResult(raw, value, request.Critical, defense.Blocked, defense.Dodged, defense.Parried, lethal, request.HitZone, defense.FlatAbsorption, defense.ResistanceModifier, knockedDown);
    }
}
