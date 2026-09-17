using System;
using System.Collections.Generic;
using System.Linq;
using Game.Combat.Data;
namespace Game.Combat.Interfaces;
public interface ICombatSaveProvider
{
    CombatSaveData Capture(string entityId);
    void Restore(string entityId, CombatSaveData data);
}
