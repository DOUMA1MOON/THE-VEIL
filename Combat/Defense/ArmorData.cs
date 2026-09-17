using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Defense;
public sealed class ArmorData
{
    public float FlatReduction { get; init; }
    public IReadOnlyDictionary<Damage.DamageType,float> Resistances { get; init; } =
        new Dictionary<Damage.DamageType,float>();
}
