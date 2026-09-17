namespace Game.World.Core;

public readonly record struct WorldCoordinate(double X, double Y, double Z)
{
    public static readonly WorldCoordinate Zero = new(0, 0, 0);
}

public readonly record struct WorldBounds(WorldCoordinate Min, WorldCoordinate Max)
{
    public bool Contains(WorldCoordinate point) =>
        point.X >= Min.X && point.X <= Max.X &&
        point.Y >= Min.Y && point.Y <= Max.Y &&
        point.Z >= Min.Z && point.Z <= Max.Z;
}
