using System;
using Game.Characters.Core;

namespace Game.Characters.Interfaces
{
    public interface ICharacterEvents
    {
        event Action<CharacterState>? StateChanged;
        event Action<float>? HealthChanged;
        event Action<float>? StaminaChanged;
        event Action? AvailabilityChanged;
    }
}
