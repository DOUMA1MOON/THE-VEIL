using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Interfaces;
public interface ICombatTarget : ICombatEntity
{
    bool IsAlive { get; }
}
