namespace Game.Inventory.Interfaces;
/// <summary>Atomic character-effect boundary. Implementations must leave authoritative character state unchanged when the operation returns false or throws.</summary>
public interface IInventoryEffectTransactionProvider
{
    bool CanApplyRestore(float healthAmount, float staminaAmount);
    bool TryApplyRestore(float healthAmount, float staminaAmount);
}
