namespace Game.Combat.Interfaces;

public interface ICombatStaminaProvider
{
    bool TrySpend(string entityId, float amount);
}

/// <summary>Resolves the existing stamina provider belonging to a combat entity.</summary>
public interface ICombatStaminaProviderResolver
{
    bool TryGet(string entityId, out ICombatStaminaProvider provider);
}
