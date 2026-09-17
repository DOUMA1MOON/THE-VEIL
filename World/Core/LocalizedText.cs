namespace Game.World.Core;

public readonly record struct LocalizedTextKey(string Key)
{
    public bool IsValid => !string.IsNullOrWhiteSpace(Key);
    public override string ToString() => Key;
}
