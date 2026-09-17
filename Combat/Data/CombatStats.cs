using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Data;
public sealed class CombatStats
{
    public float AttackMultiplier { get; set; } = 1f;
    public float DefenseMultiplier { get; set; } = 1f;
    public float CriticalChanceBonus { get; set; }
    public float CriticalMultiplierBonus { get; set; }
    public float DodgeChance { get; set; }
    public float ParryChance { get; set; }
    public void Clamp()
    {
        AttackMultiplier = float.IsFinite(AttackMultiplier) ? System.MathF.Max(0, AttackMultiplier) : 1;
        DefenseMultiplier = float.IsFinite(DefenseMultiplier) ? System.MathF.Max(0, DefenseMultiplier) : 1;
        CriticalChanceBonus = System.Math.Clamp(CriticalChanceBonus, 0, 1);
        CriticalMultiplierBonus = System.MathF.Max(0, CriticalMultiplierBonus);
        DodgeChance = System.Math.Clamp(DodgeChance, 0, 1);
        ParryChance = System.Math.Clamp(ParryChance, 0, 1);
    }
}
