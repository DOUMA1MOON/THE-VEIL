using System;
using Game.Characters.Core;
using Game.Characters.Data;
using Game.Characters.Animation;
using Game.Characters.Interfaces;

namespace Game.Characters.Movement
{
    // Movement intent and character-side parameters. World/engine remains authoritative for collision and displacement.
    public sealed class CharacterMovementController : ICharacterMovement
    {
        private readonly Character _character;
        private readonly IWorldCharacterContext _world;
        private float _forward;
        private float _right;
        private bool _jumpRequested;
        private bool _runRequested;
        private bool _sprintRequested;

        public MovementSettings Settings { get; }
        public bool IsCrouching { get; private set; }
        public bool IsMoving => MathF.Abs(_forward) > 0.01f || MathF.Abs(_right) > 0.01f;
        public float CurrentSpeed { get; private set; }
        public float Lean { get; private set; }

        public CharacterMovementController(Character character, MovementSettings settings, IWorldCharacterContext world)
        {
            _character = character ?? throw new ArgumentNullException(nameof(character));
            Settings = settings ?? throw new ArgumentNullException(nameof(settings));
            Settings.Validate();
            _world = world ?? throw new ArgumentNullException(nameof(world));
        }

        public void SetCrouching(bool crouching)
        {
            IsCrouching = crouching;
            _character.Animation.SetCrouching(crouching);
        }

        public void SetMoveInput(float forward, float right)
        {
            _forward = Math.Clamp(forward, -1f, 1f);
            _right = Math.Clamp(right, -1f, 1f);
        }

        public void RequestJump() => _jumpRequested = true;
        public void SetRunRequested(bool requested) => _runRequested = requested;
        public void SetSprintRequested(bool requested) => _sprintRequested = requested;

        public void SetLean(float lean)
        {
            Lean = Math.Clamp(lean, -1f, 1f);
            _character.Animation.SetLean(Lean);
        }

        public void Turn(float yawDelta)
        {
            if (float.IsNaN(yawDelta) || float.IsInfinity(yawDelta)) return;
            var t = _character.Transform;
            var updated = new CharacterTransformData(t.X, t.Y, t.Z, t.Pitch, t.Yaw + yawDelta, t.Roll);
            ApplyWorldTransform(updated);
            _character.Animation.SetSlot(AnimationSlot.Turn);
        }

        public void Tick(float deltaTime)
        {
            var surface = _world.GetSurfaceAt(_character.Transform);
            Tick(deltaTime, surface);
        }

        public void Tick(float deltaTime, SurfaceType surface)
        {
            if (deltaTime <= 0f) return;

            var magnitude = MathF.Min(1f, MathF.Sqrt(_forward * _forward + _right * _right));
            if (_jumpRequested && !IsCrouching)
            {
                _character.SetState(CharacterState.Jumping);
                _jumpRequested = false;
            }
            else if (magnitude <= 0.01f)
            {
                CurrentSpeed = 0f;
                _character.SetState(CharacterState.Idle);
            }
            else if (_sprintRequested && !IsCrouching)
            {
                CurrentSpeed = Settings.SprintSpeed * magnitude;
                _character.SetState(CharacterState.Sprinting);
            }
            else if (_runRequested && !IsCrouching)
            {
                CurrentSpeed = Settings.RunSpeed * magnitude;
                _character.SetState(CharacterState.Running);
            }
            else
            {
                CurrentSpeed = Settings.WalkSpeed * magnitude * (IsCrouching ? Settings.CrouchSpeedMultiplier : 1f);
                _character.SetState(CharacterState.Walking);
            }

            _character.Animation.SetMovementSpeed(Settings.SprintSpeed <= 0f ? 0f : CurrentSpeed / Settings.SprintSpeed);

            if (IsMoving && CurrentSpeed > 0f)
            {
                var t = _character.Transform;
                var length = MathF.Sqrt(_forward * _forward + _right * _right);
                var nx = _forward / length;
                var nz = _right / length;
                var distance = CurrentSpeed * deltaTime;
                var proposed = new CharacterTransformData(
                    t.X + nx * distance,
                    t.Y,
                    t.Z + nz * distance,
                    t.Pitch,
                    t.Yaw,
                    t.Roll);
                ApplyWorldTransform(proposed);
            }

            // The World-supplied surface is passed through the contract for future terrain-dependent behavior.
            _character.SetWorldPosition(new CharacterPositionData(
                _character.WorldPosition.RegionId,
                _character.WorldPosition.LocationId,
                _character.WorldPosition.PointOfInterestId,
                surface));
        }

        private void ApplyWorldTransform(CharacterTransformData transform)
        {
            if (_world.IsPositionValid(transform) &&
                _world.TrySetPosition(_character.Definition.CharacterId, transform, out var position))
            {
                _character.SetTransform(transform);
                _character.SetWorldPosition(position);
            }
        }
    }
}
