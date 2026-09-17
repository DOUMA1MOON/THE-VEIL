using System;
using Game.Characters.Core;

namespace Game.Characters.Camera
{
    // Camera policy only. Rendering, collision casts and engine camera objects remain external.
    public sealed class CharacterCameraRig
    {
        public CameraMode Mode { get; private set; } = CameraMode.ThirdPerson;
        public float Distance { get; private set; } = 3.0f;
        public float Yaw { get; private set; }
        public float Pitch { get; private set; }
        public float CollisionPadding { get; private set; } = 0.1f;
        public CharacterCameraTarget FollowTarget { get; private set; }

        public void SetMode(CameraMode mode) => Mode = mode;
        public void SetDistance(float distance) => Distance = Math.Clamp(distance, 0f, 100f);
        public void SetCollisionPadding(float padding) => CollisionPadding = Math.Clamp(padding, 0f, 2f);

        public void Follow(CharacterTransformData transform) =>
            FollowTarget = new CharacterCameraTarget(transform.X, transform.Y, transform.Z);

        public void Rotate(float yawDelta, float pitchDelta)
        {
            Yaw += yawDelta;
            Pitch = Math.Clamp(Pitch + pitchDelta, -89f, 89f);
        }

        public float ResolveDistance(CharacterCameraTarget target, ICameraCollisionResolver resolver)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            if (Mode == CameraMode.FirstPerson) return 0f;
            Distance = Math.Clamp(resolver.ResolveDistance(target, Distance, CollisionPadding), 0f, 100f);
            return Distance;
        }
    }
}
