using System;
using System.Collections.Generic;
using System.Linq;
using Game.Combat.Damage;
using Game.Combat.Defense;
namespace Game.Combat.Interfaces;
public interface ICombatDefenseProvider
{
    DefenseResult Evaluate(string targetId, DamageRequest request);
}
