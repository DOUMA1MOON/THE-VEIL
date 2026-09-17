using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Weapons;
public interface IWeaponRuntime
{
    bool CanFire(long timestamp);
    void MarkFired(long timestamp);
}
