namespace Game.Combat.Interfaces;

public interface ICombatWorldContextProvider
{
    bool TryGetContext(string entityId, out string? regionId, out string? locationId);
}
