namespace Game.Characters.Core
{
    // Engine-neutral world transform. World remains the owner of spatial semantics.
    public readonly struct CharacterTransformData
    {
        public readonly float X;
        public readonly float Y;
        public readonly float Z;
        public readonly float Pitch;
        public readonly float Yaw;
        public readonly float Roll;

        public CharacterTransformData(float x, float y, float z, float pitch, float yaw, float roll)
        {
            X = x; Y = y; Z = z;
            Pitch = pitch; Yaw = yaw; Roll = roll;
        }
    }
}
