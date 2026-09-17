using System;
using System.Collections.Generic;

namespace Game.NPC.Relations;

public sealed record NPCMemoryEvent(string EventId, DateTimeOffset Timestamp, int Importance, string Source, string Result, string? SubjectId = null, string? Category = null);

public sealed class NPCMemory
{
    private readonly List<NPCMemoryEvent> _events = new();
    public IReadOnlyList<NPCMemoryEvent> Events => _events;
    public void Remember(NPCMemoryEvent memory)
    {
        if (memory is null || string.IsNullOrWhiteSpace(memory.EventId) || string.IsNullOrWhiteSpace(memory.Source)) return;
        var normalized = memory with { Importance = Math.Clamp(memory.Importance, 0, 100) };
        _events.RemoveAll(x => x.EventId == normalized.EventId);
        _events.Add(normalized); _events.Sort((a,b)=>b.Timestamp.CompareTo(a.Timestamp));
        while(_events.Count>100)_events.RemoveAt(_events.Count-1);
    }
    public IReadOnlyList<NPCMemoryEvent> ImportantEvents(int minimumImportance=50){var r=new List<NPCMemoryEvent>();foreach(var e in _events)if(e.Importance>=minimumImportance)r.Add(e);return r;}
    public void Restore(IEnumerable<NPCMemoryEvent> events){if(events is null)throw new ArgumentNullException(nameof(events));_events.Clear();foreach(var e in events)Remember(e);}
}
