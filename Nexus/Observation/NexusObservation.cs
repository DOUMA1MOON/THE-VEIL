namespace Game.Nexus.Observation;
public sealed record NexusObservation(string Id,string SubjectId,string SourceId,int Importance,float Confidence,DateTimeOffset Timestamp=default);
public interface INexusObservationSource { bool TryObserve(string subjectId,out NexusObservation observation); }
public sealed class NexusObservationService
{
    private readonly List<INexusObservationSource> _sources=new();
    public void AddSource(INexusObservationSource source){if(source is null)throw new ArgumentNullException(nameof(source));_sources.Add(source);}
    public bool TryObserve(string subjectId,out NexusObservation observation)
    {
        foreach(var s in _sources)if(s.TryObserve(subjectId,out observation!))return true;
        observation=null!;return false;
    }
}
