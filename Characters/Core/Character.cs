using System;
using Game.Characters.Animation;
using Game.Characters.Data;
using Game.Characters.Interfaces;

namespace Game.Characters.Core
{
    public sealed class Character : ICharacter, ICharacterEvents
    {
        public CharacterDefinition Definition { get; }
        public CharacterTransformData Transform { get; private set; }
        public CharacterPositionData WorldPosition { get; private set; }
        public CharacterStats Stats { get; }
        public CharacterState State { get; private set; }
        public CharacterVisualData Visuals { get; }
        public CharacterAnimationData Animation { get; }
        public bool IsAvailable { get; private set; } = true;

        public event Action<CharacterState>? StateChanged;
        public event Action<float>? HealthChanged;
        public event Action<float>? StaminaChanged;
        public event Action? AvailabilityChanged;

        public Character(
            CharacterDefinition definition,
            CharacterTransformData transform,
            CharacterPositionData worldPosition,
            CharacterStats stats,
            CharacterVisualData visuals)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Transform = transform;
            WorldPosition = worldPosition.Validate();
            Stats = stats ?? throw new ArgumentNullException(nameof(stats));
            Visuals = visuals ?? throw new ArgumentNullException(nameof(visuals));
            Animation = new CharacterAnimationData();
            State = CharacterState.Idle;
            Stats.Clamp();
        }

        public void SetTransform(CharacterTransformData transform) => Transform = transform;

        public void SetWorldPosition(CharacterPositionData position) => WorldPosition = position.Validate();

        public void SetAvailability(bool available)
        {
            if (IsAvailable == available) return;
            IsAvailable = available;
            AvailabilityChanged?.Invoke();
        }

        public void SetState(CharacterState state)
        {
            if (State == state) return;
            State = state;
            Animation.SetState(state);
            StateChanged?.Invoke(state);
        }

        public bool TryApplyHealthChange(float delta)
        {
            if (float.IsNaN(delta) || float.IsInfinity(delta)) return false;
            var previous = Stats.CurrentHealth;
            Stats.CurrentHealth = Math.Clamp(previous + delta, 0f, Stats.MaxHealth);

            if (Stats.CurrentHealth <= 0f)
                SetState(CharacterState.Defeated);
            else if (Stats.CurrentHealth <= Stats.CriticalHealthThreshold)
                SetState(CharacterState.Critical);
            else if (State == CharacterState.Critical || State == CharacterState.Injured)
                SetState(CharacterState.Recovering);

            if (!NearlyEqual(previous, Stats.CurrentHealth))
                HealthChanged?.Invoke(Stats.CurrentHealth);
            return true;
        }

        public bool TrySpendStamina(float amount)
        {
            if (amount < 0f || float.IsNaN(amount) || float.IsInfinity(amount)) return false;
            if (Stats.CurrentStamina < amount) return false;
            if (amount == 0f) return true;

            Stats.CurrentStamina -= amount;
            StaminaChanged?.Invoke(Stats.CurrentStamina);
            return true;
        }

        public void RestoreStamina(float amount)
        {
            if (amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount)) return;
            var previous = Stats.CurrentStamina;
            Stats.CurrentStamina = Math.Clamp(previous + amount, 0f, Stats.MaxStamina);
            if (!NearlyEqual(previous, Stats.CurrentStamina))
                StaminaChanged?.Invoke(Stats.CurrentStamina);
        }

        public void RestoreHealth(float amount)
        {
            if (amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount)) return;
            var previous = Stats.CurrentHealth;
            Stats.CurrentHealth = Math.Clamp(previous + amount, 0f, Stats.MaxHealth);
            if (Stats.CurrentHealth > Stats.CriticalHealthThreshold &&
                (State == CharacterState.Critical || State == CharacterState.Injured))
                SetState(CharacterState.Recovering);
            if (!NearlyEqual(previous, Stats.CurrentHealth))
                HealthChanged?.Invoke(Stats.CurrentHealth);
        }

        private static bool NearlyEqual(float a, float b) => MathF.Abs(a - b) < 0.0001f;
    }
}
