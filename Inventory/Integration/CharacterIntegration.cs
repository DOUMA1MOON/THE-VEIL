using System;
using Game.Characters.Core;
using Game.Inventory.Interfaces;

namespace Game.Inventory.Integration;

/// <summary>Bridges Inventory effects to the authoritative Character state; no parallel health/stamina state exists.</summary>
public sealed class CharacterIntegration : IInventoryCharacterProvider, IInventoryStaminaProvider, IInventoryEffectTransactionProvider
{
    private readonly Character _character;
    public string CharacterId => _character.Definition.CharacterId;
    public bool IsAvailable => _character.IsAvailable;
    public CharacterIntegration(Character character) => _character = character ?? throw new ArgumentNullException(nameof(character));

    public bool TryRestoreHealth(float amount)
    {
        if (!ValidPositive(amount) || !IsAvailable) return false;
        try { _character.RestoreHealth(amount); return true; }
        catch { return false; }
    }

    public bool TryRestoreStamina(float amount)
    {
        if (!ValidPositive(amount) || !IsAvailable) return false;
        try { _character.RestoreStamina(amount); return true; }
        catch { return false; }
    }

    public bool CanApplyRestore(float healthAmount, float staminaAmount)
        => IsAvailable && ValidNonNegative(healthAmount) && ValidNonNegative(staminaAmount) && (healthAmount > 0f || staminaAmount > 0f);

    public bool TryApplyRestore(float healthAmount, float staminaAmount)
    {
        if (!CanApplyRestore(healthAmount, staminaAmount)) return false;

        // Character exposes authoritative mutable Stats and a state transition API.
        // Snapshot them before invoking methods that may notify external listeners.
        var oldHealth = _character.Stats.CurrentHealth;
        var oldStamina = _character.Stats.CurrentStamina;
        var oldState = _character.State;

        try
        {
            if (healthAmount > 0f) _character.RestoreHealth(healthAmount);
            if (staminaAmount > 0f) _character.RestoreStamina(staminaAmount);
            return true;
        }
        catch
        {
            // Restore the authoritative state without introducing a second health/stamina store.
            _character.Stats.CurrentHealth = oldHealth;
            _character.Stats.CurrentStamina = oldStamina;
            _character.SetState(oldState);
            return false;
        }
    }

    private static bool ValidPositive(float value) => value > 0f && ValidNonNegative(value);
    private static bool ValidNonNegative(float value) => !float.IsNaN(value) && !float.IsInfinity(value) && value >= 0f;
}
