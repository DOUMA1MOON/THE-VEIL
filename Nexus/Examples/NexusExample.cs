namespace Game.Nexus.Examples;
using Game.Nexus.Core;
using Game.Nexus.Decision;
public static class NexusExample
{
    public static void Configure(Nexus nexus)
    {
        nexus.Initialize();
        nexus.Access.Upsert(new("toa.systems",NexusAccessLevel.ToaLevel,true));
        nexus.Access.Upsert(new("corporate.systems",NexusAccessLevel.Corporate));
        nexus.ObservePlayer("player",NexusRelationToPlayer.Observed);
        var decision=nexus.Evaluate(new NexusDecisionContext(InformationIncomplete:true,AccessLevel:nexus.State.AccessLevel));
        _=decision;
    }
}
