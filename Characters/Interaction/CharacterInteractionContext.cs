using System;
using Game.Characters.Interfaces;

namespace Game.Characters.Interaction
{
    public sealed class CharacterInteractionContext : ICharacterInteractionContext
    {
        public string CharacterId { get; }
        public float DistanceToTarget { get; }
        public bool IsCharacterAvailable { get; }

        public CharacterInteractionContext(string characterId, float distanceToTarget, bool isCharacterAvailable = true)
        {
            if (string.IsNullOrWhiteSpace(characterId)) throw new ArgumentException("Character ID is required.", nameof(characterId));
            CharacterId = characterId;
            DistanceToTarget = Math.Max(0f, distanceToTarget);
            IsCharacterAvailable = isCharacterAvailable;
        }
    }
}
