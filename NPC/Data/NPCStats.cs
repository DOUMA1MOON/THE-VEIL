using System;

namespace Game.NPC.Data;

public sealed record NPCStats(
    float MaxHealth = 100f,
    float HealthRecoveryPerSecond = 0f,
    float CriticalHealthThreshold = 20f,
    float MaxStamina = 100f,
    float StaminaRecoveryPerSecond = 0f,
    float InteractionReach = 2f)
{
    public void Validate()
    {
        if (!FinitePositive(MaxHealth) || !FinitePositive(MaxStamina)) throw new ArgumentOutOfRangeException(nameof(MaxHealth));
        if (!FiniteNonNegative(HealthRecoveryPerSecond) || !FiniteNonNegative(StaminaRecoveryPerSecond)) throw new ArgumentOutOfRangeException(nameof(HealthRecoveryPerSecond));
        if (!FiniteNonNegative(CriticalHealthThreshold) || CriticalHealthThreshold > MaxHealth) throw new ArgumentOutOfRangeException(nameof(CriticalHealthThreshold));
        if (!FiniteNonNegative(InteractionReach)) throw new ArgumentOutOfRangeException(nameof(InteractionReach));
    }

    private static bool FinitePositive(float value) => value > 0f && !float.IsNaN(value) && !float.IsInfinity(value);
    private static bool FiniteNonNegative(float value) => value >= 0f && !float.IsNaN(value) && !float.IsInfinity(value);
}
