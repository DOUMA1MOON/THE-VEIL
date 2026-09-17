using Game.Characters.Core;

namespace Game.Characters.Animation
{
    // Engine-neutral animation parameters. A renderer/animation adapter consumes these values.
    public sealed class CharacterAnimationData
    {
        public AnimationSlot CurrentSlot { get; private set; } = AnimationSlot.Idle;
        public float NormalizedMovementSpeed { get; private set; }
        public float Lean { get; private set; }
        public bool IsCrouching { get; private set; }

        public void SetState(CharacterState state)
        {
            CurrentSlot = state switch
            {
                CharacterState.Walking => AnimationSlot.Walk,
                CharacterState.Running => AnimationSlot.Run,
                CharacterState.Sprinting => AnimationSlot.Sprint,
                CharacterState.Jumping => AnimationSlot.Jump,
                CharacterState.Falling => AnimationSlot.Fall,
                CharacterState.Interacting => AnimationSlot.Interact,
                CharacterState.Injured or CharacterState.Critical => AnimationSlot.Injured,
                CharacterState.Defeated or CharacterState.Dead => AnimationSlot.Death,
                _ => IsCrouching ? AnimationSlot.Crouch : AnimationSlot.Idle
            };
        }

        public void SetSlot(AnimationSlot slot) => CurrentSlot = slot;
        public void SetMovementSpeed(float normalizedSpeed) =>
            NormalizedMovementSpeed = System.Math.Clamp(normalizedSpeed, 0f, 1f);
        public void SetLean(float value) => Lean = System.Math.Clamp(value, -1f, 1f);

        public void SetCrouching(bool value)
        {
            IsCrouching = value;
            if (value) CurrentSlot = AnimationSlot.Crouch;
        }
    }
}
