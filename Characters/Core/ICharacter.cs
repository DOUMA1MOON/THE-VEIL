using Game.Characters.Animation;
using Game.Characters.Data;
using Game.Characters.Interfaces;

namespace Game.Characters.Core
{
    public interface ICharacter
    {
        CharacterDefinition Definition { get; }
        CharacterTransformData Transform { get; }
        CharacterPositionData WorldPosition { get; }
        CharacterStats Stats { get; }
        CharacterState State { get; }
        CharacterVisualData Visuals { get; }
        CharacterAnimationData Animation { get; }
        bool IsAvailable { get; }
    }
}
