namespace Game.World.Core;

public readonly record struct WorldId(string Value)
{
    public bool IsValid => !string.IsNullOrWhiteSpace(Value);

    public override string ToString() => Value;

    public static WorldId Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("World ID cannot be empty.", nameof(value));

        return new WorldId(value.Trim());
    }
}
