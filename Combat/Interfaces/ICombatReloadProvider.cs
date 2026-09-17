namespace Game.Combat.Interfaces;

/// <summary>Optional Inventory-side reload transaction. Combat owns timing, Inventory owns ammunition state.</summary>
public interface ICombatReloadProvider
{
    bool TryBeginReload(string entityId, string weaponId);
    bool TryCompleteReload(string entityId, string weaponId);
    bool TryCancelReload(string entityId, string weaponId);
}
