using System;
using Game.Characters.Core;

namespace Game.Characters.Data
{
    public sealed class CharacterLocalizationKeys
    {
        public static CharacterLocalizationKeys Empty { get; } = new CharacterLocalizationKeys(
            "", "", "", "", "", "", "", "", "", "", "", "", "", "");

        public string Idle { get; }
        public string Walking { get; }
        public string Running { get; }
        public string Sprinting { get; }
        public string Jumping { get; }
        public string Falling { get; }
        public string Interacting { get; }
        public string Injured { get; }
        public string Recovering { get; }
        public string Stunned { get; }
        public string Critical { get; }
        public string Defeated { get; }
        public string Dead { get; }
        public string UnavailableMessage { get; }

        public CharacterLocalizationKeys(
            string idle,
            string walking,
            string running,
            string sprinting,
            string jumping,
            string falling,
            string interacting,
            string injured,
            string recovering,
            string stunned,
            string critical,
            string defeated,
            string dead,
            string unavailableMessage)
        {
            Idle = OptionalKey(idle); Walking = OptionalKey(walking); Running = OptionalKey(running);
            Sprinting = OptionalKey(sprinting); Jumping = OptionalKey(jumping); Falling = OptionalKey(falling);
            Interacting = OptionalKey(interacting); Injured = OptionalKey(injured); Recovering = OptionalKey(recovering);
            Stunned = OptionalKey(stunned); Critical = OptionalKey(critical); Defeated = OptionalKey(defeated);
            Dead = OptionalKey(dead); UnavailableMessage = OptionalKey(unavailableMessage);
        }

        public string GetStatusKey(CharacterState state) => state switch
        {
            CharacterState.Idle => Idle,
            CharacterState.Walking => Walking,
            CharacterState.Running => Running,
            CharacterState.Sprinting => Sprinting,
            CharacterState.Jumping => Jumping,
            CharacterState.Falling => Falling,
            CharacterState.Interacting => Interacting,
            CharacterState.Injured => Injured,
            CharacterState.Recovering => Recovering,
            CharacterState.Stunned => Stunned,
            CharacterState.Critical => Critical,
            CharacterState.Defeated => Defeated,
            CharacterState.Dead => Dead,
            _ => string.Empty
        };

        private static string OptionalKey(string value) =>
            string.IsNullOrWhiteSpace(value) ? string.Empty : LocalizationKey.Require(value, nameof(value));
    }
}
