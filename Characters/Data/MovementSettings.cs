using System;

namespace Game.Characters.Data
{
    public sealed class MovementSettings
    {
        public float WalkSpeed { get; init; } = 1.6f;
        public float RunSpeed { get; init; } = 4.0f;
        public float SprintSpeed { get; init; } = 6.5f;
        public float JumpSpeed { get; init; } = 5.0f;
        public float RotationSpeedDegreesPerSecond { get; init; } = 180f;
        public float CrouchSpeedMultiplier { get; init; } = 0.55f;

        public void Validate()
        {
            if (WalkSpeed < 0f || RunSpeed < 0f || SprintSpeed < 0f || JumpSpeed < 0f ||
                RotationSpeedDegreesPerSecond < 0f || CrouchSpeedMultiplier < 0f || CrouchSpeedMultiplier > 1f)
                throw new ArgumentOutOfRangeException(nameof(CrouchSpeedMultiplier), "Movement settings contain an invalid value.");
        }
    }
}
