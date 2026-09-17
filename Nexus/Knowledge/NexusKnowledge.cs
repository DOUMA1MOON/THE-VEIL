namespace Game.Nexus.Knowledge;
using Game.Nexus.Core;
public sealed record NexusKnowledgeRecord(string Id, NexusKnowledgeKind Kind, string SubjectId, string SourceId, int Importance,
    float Confidence, NexusTruthMode TruthMode=NexusTruthMode.FullTruth, DateTimeOffset Timestamp=default);
public sealed class NexusKnowledgeStore
{
    private readonly Dictionary<string,NexusKnowledgeRecord> _records=new(StringComparer.Ordinal);
    public IReadOnlyCollection<NexusKnowledgeRecord> Records=>_records.Values;
    public void Learn(NexusKnowledgeRecord record)
    {
        if(record is null||string.IsNullOrWhiteSpace(record.Id)||string.IsNullOrWhiteSpace(record.SourceId))throw new ArgumentException("Invalid knowledge.");
        _records[record.Id]=record with { Importance=Math.Clamp(record.Importance,0,100), Confidence=Math.Clamp(record.Confidence,0,1),
            Timestamp=record.Timestamp==default?DateTimeOffset.UtcNow:record.Timestamp };
    }
    public bool TryGet(string id,out NexusKnowledgeRecord record)=>_records.TryGetValue(id,out record!);
    public IReadOnlyList<NexusKnowledgeRecord> FindSubject(string subjectId)=>_records.Values.Where(x=>x.SubjectId==subjectId).OrderByDescending(x=>x.Importance).ToList();
    public void Restore(IEnumerable<NexusKnowledgeRecord> records){_records.Clear();foreach(var r in records)Learn(r);}
}
