namespace Game.Dialogue.Knowledge;

public sealed class KnowledgeStore : IKnowledgeStore
{
    private readonly Dictionary<string, KnowledgeRecord> _records = new(StringComparer.Ordinal);
    public IReadOnlyList<KnowledgeRecord> Records => _records.Values.ToList();
    public bool Has(string knowledgeId) => _records.ContainsKey(knowledgeId);
    public bool HasSubject(string subjectId) => _records.Values.Any(x => string.Equals(x.SubjectId, subjectId, StringComparison.Ordinal));
    public bool TryGet(string knowledgeId, out KnowledgeRecord record) => _records.TryGetValue(knowledgeId, out record!);
    public void Learn(KnowledgeRecord record)
    {
        if (record is null || string.IsNullOrWhiteSpace(record.Id) || string.IsNullOrWhiteSpace(record.SourceId)) return;
        var normalized = record with { Confidence = Math.Clamp(record.Confidence, 0f, 1f) };
        _records[normalized.Id] = normalized;
    }
    public void Forget(string knowledgeId) => _records.Remove(knowledgeId);
    public IReadOnlyList<KnowledgeRecord> FindBySubject(string subjectId) =>
        _records.Values.Where(x => string.Equals(x.SubjectId, subjectId, StringComparison.Ordinal)).ToList();
}