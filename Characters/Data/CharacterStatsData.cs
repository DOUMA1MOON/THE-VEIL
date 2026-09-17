namespace Game.Characters.Data
{
    public sealed class CharacterStatsData
    {
        public float MaxHealth { get; init; } = 100f;
        public float HealthRecoveryPerSecond { get; init; } = 0f;
        public float CriticalHealthThreshold { get; init; } = 20f;

        public float MaxStamina { get; init; } = 100f;
        public float StaminaRecoveryPerSecond { get; init; } = 0f;

        public float InteractionReach { get; init; } = 2f;
    }
}
