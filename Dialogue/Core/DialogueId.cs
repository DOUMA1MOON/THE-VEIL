namespace Game.Dialogue.Core;

public readonly record struct DialogueId(string Value)
{
    public bool IsValid => !string.IsNullOrWhiteSpace(Value);
    public override string ToString() => Value;
}