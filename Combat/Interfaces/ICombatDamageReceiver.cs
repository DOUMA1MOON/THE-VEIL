using System;
using System.Collections.Generic;
using System.Linq;
using Game.Combat.Damage;
namespace Game.Combat.Interfaces;
public interface ICombatDamageReceiver
{
    bool CanReceiveDamage(DamageRequest request);
    bool ApplyDamage(DamageRequest request, DamageResult result);
}
