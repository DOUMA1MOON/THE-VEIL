namespace Game.Nexus.Decision;
using Game.Nexus.Core;
using Game.Nexus.Priorities;
public sealed record NexusDecisionContext(
    bool ToaInImmediateDanger=false, bool GlobalThreat=false, bool KeySystemAtRisk=false,
    bool ToaOrderActive=false, bool OrderConflictsWithProtection=false, bool InformationIncomplete=false,
    float ThreatScore=0, NexusAccessLevel AccessLevel=NexusAccessLevel.Public);
public sealed record NexusDecision(string Id, NexusActionKind Action, string Reason, IReadOnlyList<string> PriorityIds, bool RequiresConfirmation=false);
public interface INexusDecisionEngine { NexusDecision Decide(NexusDecisionContext context); }
public sealed class NexusDecisionEngine : INexusDecisionEngine
{
    private readonly NexusPrioritySet _priorities;
    public NexusDecisionEngine(NexusPrioritySet priorities)=>_priorities=priorities??throw new ArgumentNullException(nameof(priorities));
    public NexusDecision Decide(NexusDecisionContext c)
    {
        if(c.ToaInImmediateDanger)
            return new("protect-toa",NexusActionKind.Protect,"Immediate threat to TOA.",new[]{"toa.protection"},false);
        if(c.OrderConflictsWithProtection)
            return new("protection-over-order",NexusActionKind.Protect,"Protection priority supersedes a conflicting secondary order.",new[]{"toa.protection","toa.critical_orders"},false);
        if(c.GlobalThreat && c.AccessLevel>=NexusAccessLevel.Strategic)
            return new("contain-global-threat",NexusActionKind.Contain,"A global threat is sufficiently evidenced for containment.",new[]{"world.global_threat"},false);
        if(c.KeySystemAtRisk && c.AccessLevel>=NexusAccessLevel.Defensive)
            return new("secure-system",NexusActionKind.Command,"Key system requires defensive action.",new[]{"systems.key"},false);
        if(c.ToaOrderActive) return new("execute-order",NexusActionKind.Command,"Authorized TOA order is active.",new[]{"toa.critical_orders"},true);
        if(c.InformationIncomplete) return new("investigate",NexusActionKind.Investigate,"Available evidence is insufficient for a high-impact action.",new[]{"world.global_threat"},false);
        return new("observe",NexusActionKind.Observe,"No higher-priority action is currently justified.",new[]{"secrets.preservation"},false);
    }
}
