using Game.Dialogue.Core;

namespace Game.Dialogue.Data;

public sealed class DialogueDefinition
{
    public string Id { get; }
    public string EntryNodeId { get; }
    public IReadOnlyList<DialogueNodeDefinition> Nodes { get; }
    public DialogueMode Mode { get; }
    public DialogueDefinition(string id, string entryNodeId, IEnumerable<DialogueNodeDefinition> nodes, DialogueMode mode = DialogueMode.Normal)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Dialogue id is required.", nameof(id));
        if (string.IsNullOrWhiteSpace(entryNodeId)) throw new ArgumentException("Entry node id is required.", nameof(entryNodeId));
        var list = (nodes ?? throw new ArgumentNullException(nameof(nodes))).ToList();
        if (list.Count == 0) throw new ArgumentException("Dialogue requires nodes.", nameof(nodes));
        if (list.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != list.Count)
            throw new ArgumentException("Dialogue node ids must be unique.", nameof(nodes));
        if (!list.Any(x => x.Id == entryNodeId)) throw new ArgumentException("Entry node does not exist.", nameof(entryNodeId));
        Id = id; EntryNodeId = entryNodeId; Nodes = list; Mode = mode;
    }
}