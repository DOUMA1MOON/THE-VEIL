using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Defense;
public sealed class ResistanceData
{
    public IReadOnlyDictionary<Damage.DamageType,float> Multipliers { get; init; } =
        new Dictionary<Damage.DamageType,float>();
}
