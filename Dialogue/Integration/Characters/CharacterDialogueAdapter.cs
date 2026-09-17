using Game.Characters.Core;

namespace Game.Dialogue.Integration.Characters;

public static class CharacterDialogueAdapter
{
    public static bool CanTalk(Character character) =>
        character is not null && character.IsAvailable && character.State is not CharacterState.Dead and not CharacterState.Defeated;
}