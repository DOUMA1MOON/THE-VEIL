using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Interfaces;
public interface ICombatEquipmentProvider
{
    bool TryGetArmor(string entityId, out Defense.ArmorData armor);
}
