namespace Game.Dialogue.Data;

public interface IDialogueRepository
{
    bool TryGet(string id, out DialogueDefinition definition);
    IReadOnlyList<DialogueDefinition> All { get; }
}

public sealed class InMemoryDialogueRepository : IDialogueRepository
{
    private readonly Dictionary<string, DialogueDefinition> _items = new(StringComparer.Ordinal);
    public IReadOnlyList<DialogueDefinition> All => _items.Values.ToList();
    public void Add(DialogueDefinition definition)
    {
        if (definition is null) throw new ArgumentNullException(nameof(definition));
        if (!_items.TryAdd(definition.Id, definition)) throw new ArgumentException($"Duplicate dialogue '{definition.Id}'.");
    }
    public bool TryGet(string id, out DialogueDefinition definition) => _items.TryGetValue(id, out definition!);
}