using System;

namespace Game.Characters.Core
{
    public sealed class CharacterStats
    {
        public float MaxHealth { get; set; } = 100f;
        public float CurrentHealth { get; set; } = 100f;
        public float HealthRecoveryPerSecond { get; set; } = 0f;
        public float CriticalHealthThreshold { get; set; } = 20f;

        public float MaxStamina { get; set; } = 100f;
        public float CurrentStamina { get; set; } = 100f;
        public float StaminaRecoveryPerSecond { get; set; } = 0f;

        public float InteractionReach { get; set; } = 2.0f;

        public void Clamp()
        {
            MaxHealth = Math.Max(0f, MaxHealth);
            CurrentHealth = Math.Clamp(CurrentHealth, 0f, MaxHealth);
            CriticalHealthThreshold = Math.Clamp(CriticalHealthThreshold, 0f, MaxHealth);

            MaxStamina = Math.Max(0f, MaxStamina);
            CurrentStamina = Math.Clamp(CurrentStamina, 0f, MaxStamina);

            HealthRecoveryPerSecond = Math.Max(0f, HealthRecoveryPerSecond);
            StaminaRecoveryPerSecond = Math.Max(0f, StaminaRecoveryPerSecond);
            InteractionReach = Math.Max(0f, InteractionReach);
        }
    }
}
