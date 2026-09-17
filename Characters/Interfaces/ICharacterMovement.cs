using Game.Characters.Core;
using Game.Characters.Data;

namespace Game.Characters.Interfaces
{
    public interface ICharacterMovement
    {
        MovementSettings Settings { get; }
        bool IsMoving { get; }
        bool IsCrouching { get; }
        float CurrentSpeed { get; }
        float Lean { get; }
        void SetCrouching(bool crouching);
        void SetMoveInput(float forward, float right);
        void RequestJump();
        void SetRunRequested(bool requested);
        void SetSprintRequested(bool requested);
        void SetLean(float lean);
        void Turn(float yawDelta);
        void Tick(float deltaTime);
        void Tick(float deltaTime, SurfaceType surface);
    }
}
