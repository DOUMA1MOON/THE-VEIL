using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Interfaces;
public interface ICombatInput
{
    bool RequestAttack(string entityId, string? targetId = null);
    bool RequestBlock(string entityId, bool enabled);
    bool RequestDodge(string entityId);
}
