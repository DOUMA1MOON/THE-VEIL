using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Integration;
public interface INexusCombatRules
{
    bool IsCombatRestricted(string entityId);
    bool IsInvulnerable(string entityId);
    bool TryExecuteCommand(string entityId,string commandId);
}
public sealed class NexusIntegration
{
    public INexusCombatRules? Rules {get;}
    public NexusIntegration(INexusCombatRules? rules=null)=>Rules=rules;
}
