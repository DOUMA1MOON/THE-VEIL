namespace Game.Nexus.Memory;
using Game.Nexus.Core;
public sealed record NexusMemoryRecord(string Id, NexusKnowledgeKind Kind, string SubjectId, string Result, int Importance, DateTimeOffset Timestamp, string SourceId);
public sealed class NexusMemory
{
    private readonly Dictionary<string,NexusMemoryRecord> _records=new(StringComparer.Ordinal);
    public IReadOnlyCollection<NexusMemoryRecord> Records=>_records.Values;
    public void Remember(NexusMemoryRecord record)
    {
        if(record is null||string.IsNullOrWhiteSpace(record.Id)||string.IsNullOrWhiteSpace(record.SourceId))throw new ArgumentException("Invalid memory.");
        _records[record.Id]=record with { Importance=Math.Clamp(record.Importance,0,100) };
    }
    public IReadOnlyList<NexusMemoryRecord> Important(int minimum=50)=>_records.Values.Where(x=>x.Importance>=minimum).OrderByDescending(x=>x.Timestamp).ToList();
    public void Restore(IEnumerable<NexusMemoryRecord> records){_records.Clear();foreach(var r in records)Remember(r);}
}
