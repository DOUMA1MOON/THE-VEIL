namespace Game.Characters.Camera
{
    // World/engine supplies collision resolution; Characters does not implement physics or raycasts.
    public interface ICameraCollisionResolver
    {
        float ResolveDistance(CharacterCameraTarget target, float desiredDistance, float padding);
    }
}
