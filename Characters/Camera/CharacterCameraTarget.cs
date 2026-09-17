namespace Game.Characters.Camera
{
    public readonly struct CharacterCameraTarget
    {
        public float X { get; }
        public float Y { get; }
        public float Z { get; }

        public CharacterCameraTarget(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    }
}
