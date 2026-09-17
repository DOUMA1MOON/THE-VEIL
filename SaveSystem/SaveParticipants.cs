namespace Game.SaveSystem;

public abstract class SaveParticipantBase(string id, IEnumerable<string>? dependencies = null) : ISaveParticipant
{
    public string Id { get; } = string.IsNullOrWhiteSpace(id) ? throw new ArgumentException("Participant id is required.", nameof(id)) : id;
    public IReadOnlySet<string> Dependencies { get; } = (dependencies ?? Array.Empty<string>()).ToHashSet(StringComparer.Ordinal);
    public abstract IReadOnlyDictionary<string, object?> Capture();
    public abstract void Restore(IReadOnlyDictionary<string, object?> data);
    public virtual IReadOnlyList<string> Validate(IReadOnlyDictionary<string, object?> data) => Array.Empty<string>();
}
