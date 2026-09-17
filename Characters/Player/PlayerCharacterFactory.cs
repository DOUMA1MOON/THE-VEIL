using System;
using Game.Characters.Core;
using Game.Characters.Data;
using Game.Characters.Movement;
using Game.Characters.Interfaces;

namespace Game.Characters.Player
{
    public static class PlayerCharacterFactory
    {
        public static PlayerCharacter Create(
            CharacterDefinition definition,
            CharacterTransformData initialTransform,
            CharacterPositionData initialWorldPosition,
            CharacterStatsData statsData,
            CharacterVisualData visuals,
            MovementSettings movementSettings,
            IWorldCharacterContext world)
        {
            if (statsData == null) throw new ArgumentNullException(nameof(statsData));
            if (visuals == null) throw new ArgumentNullException(nameof(visuals));
            if (movementSettings == null) throw new ArgumentNullException(nameof(movementSettings));
            if (world == null) throw new ArgumentNullException(nameof(world));

            var stats = new CharacterStats
            {
                MaxHealth = statsData.MaxHealth,
                CurrentHealth = statsData.MaxHealth,
                HealthRecoveryPerSecond = statsData.HealthRecoveryPerSecond,
                CriticalHealthThreshold = statsData.CriticalHealthThreshold,
                MaxStamina = statsData.MaxStamina,
                CurrentStamina = statsData.MaxStamina,
                StaminaRecoveryPerSecond = statsData.StaminaRecoveryPerSecond,
                InteractionReach = statsData.InteractionReach
            };

            var character = new Character(definition, initialTransform, initialWorldPosition, stats, visuals);
            var movement = new CharacterMovementController(character, movementSettings, world);
            return new PlayerCharacter(character, movement);
        }
    }
}
