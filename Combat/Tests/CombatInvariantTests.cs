using System;
using Game.Combat.Attack;
using Game.Combat.Core;
using Game.Combat.Data;
using Game.Combat.Defense;
using Game.Combat.Damage;
using Game.Combat.HitDetection;
using Game.World.Core;

namespace Game.Combat.Tests;

public static class CombatInvariantTests
{
    public static void ValidateDamagePipeline()
    {
        var request = new DamageRequest("A", "B", 100f, DamageType.Physical, WorldCoordinate.Zero, WorldCoordinate.Zero, true, null, "attack", 1, HitZone.Head);
        var attack = new AttackData("attack", AttackType.Light, DamageType.Physical, 100f, 0f, 5f, 1f, 0f, 1f, 2f);
        var result = DamageCalculator.Calculate(request, attack, new DefenseResult(.5f, false, false, false, true, 10f), new CombatStats(), new CombatRules(), 1f, 1f, 2f);
        if (result.FinalDamage <= 0f || result.HitZone != HitZone.Head || !result.Lethal) throw new InvalidOperationException("Damage pipeline invariant failed.");
    }

    public static void ValidateDefaultLethality()
    {
        var request = new DamageRequest("A", "B", 100f, DamageType.Physical, WorldCoordinate.Zero, WorldCoordinate.Zero, false, null, "attack", 1, HitZone.Torso);
        var attack = new AttackData("attack", AttackType.Light, DamageType.Physical, 100f, 0f, 5f, 1f, 0f, 1f, 2f);
        var defense = new DefenseResult(1f, IsLethal: true);
        var result = DamageCalculator.Calculate(request, attack, defense, new CombatStats(), new CombatRules(), 1f, 1f, 1f);
        if (!result.Lethal || result.FinalDamage <= 0f) throw new InvalidOperationException("Default lethal damage invariant failed.");
    }

    public static void ValidateStateTransitions()
    {
        var machine = new CombatStateMachine();
        if (!machine.TrySet(CombatState.Combat) || !machine.TrySet(CombatState.Attacking)) throw new InvalidOperationException("State transition invariant failed.");
        if (!machine.TrySet(CombatState.Dead) || machine.TrySet(CombatState.Attacking)) throw new InvalidOperationException("Terminal state invariant failed.");
    }
}
