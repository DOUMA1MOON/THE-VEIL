using Game.Characters.Core;

namespace Game.Characters.Components
{
    public sealed class CharacterStaminaComponent
    {
        private readonly Character _character;

        public CharacterStaminaComponent(Character character) => _character = character;

        public bool Spend(float amount) => _character.TrySpendStamina(amount);
        public void Recover(float amount) => _character.RestoreStamina(amount);
    }
}
