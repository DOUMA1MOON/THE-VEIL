using System;
using Game.Characters.Core;
using Game.Characters.Interfaces;

namespace Game.Characters.Player
{
    public sealed class PlayerCharacter
    {
        public Character Character { get; }
        public ICharacterMovement Movement { get; }

        public PlayerCharacter(Character character, ICharacterMovement movement)
        {
            Character = character ?? throw new ArgumentNullException(nameof(character));
            Movement = movement ?? throw new ArgumentNullException(nameof(movement));
        }
    }
}
