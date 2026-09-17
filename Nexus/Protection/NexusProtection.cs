namespace Game.Nexus.Protection;
public interface INexusProtectionActions
{
    bool LockArea(string areaId);
    bool Reroute(string routeId);
    bool Evacuate(string entityId);
    bool ActivateDefense(string defenseId);
    bool Contain(string threatId);
    bool DisableSystem(string systemId);
}
public sealed class NexusProtectionService
{
    private readonly INexusProtectionActions _actions;
    public NexusProtectionService(INexusProtectionActions actions)=>_actions=actions??throw new ArgumentNullException(nameof(actions));
    public NexusProtectionResult Protect(string toaId,IReadOnlyList<NexusProtectionStep> steps)
    {
        var completed=new List<string>();
        foreach(var s in steps)
        {
            bool ok=s.Action switch {
                NexusProtectionAction.LockArea=>_actions.LockArea(s.TargetId),
                NexusProtectionAction.Reroute=>_actions.Reroute(s.TargetId),
                NexusProtectionAction.Evacuate=>_actions.Evacuate(s.TargetId),
                NexusProtectionAction.ActivateDefense=>_actions.ActivateDefense(s.TargetId),
                NexusProtectionAction.Contain=>_actions.Contain(s.TargetId),
                NexusProtectionAction.DisableSystem=>_actions.DisableSystem(s.TargetId),
                _=>false};
            if(!ok)return new(false,completed,s.Id);
            completed.Add(s.Id);
        }
        return new(true,completed,null);
    }
}
public enum NexusProtectionAction { LockArea,Reroute,Evacuate,ActivateDefense,Contain,DisableSystem }
public sealed record NexusProtectionStep(string Id,NexusProtectionAction Action,string TargetId);
public sealed record NexusProtectionResult(bool Success,IReadOnlyList<string> CompletedSteps,string? FailedStep);
