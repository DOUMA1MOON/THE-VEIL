namespace Game.Combat.Interfaces;

/// <summary>External Story/Nexus policy. Returning false prevents both target selection and attack validation.</summary>
public interface ICombatTargetPolicyProvider
{
    bool CanSelectTarget(string sourceId, string targetId);
}
