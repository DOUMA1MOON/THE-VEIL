namespace Game.Combat.Interfaces;

public interface ICombatAreaRuleProvider
{
    bool IsCombatAllowed(string entityId, string? regionId, string? locationId);
}
