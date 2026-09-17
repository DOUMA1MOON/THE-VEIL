using Game.Characters.Core;

namespace Game.Characters.Components
{
    public sealed class CharacterHealthComponent
    {
        private readonly Character _character;

        public CharacterHealthComponent(Character character) => _character = character;

        public bool ApplyChange(float delta) => _character.TryApplyHealthChange(delta);
        public void Recover(float amount) => _character.RestoreHealth(amount);
    }
}
