namespace Game.Nexus.Priorities;
public sealed record NexusPriority(string Id, int Weight, bool RequiresToaAuthorization=false, bool IsProtection=false);
public sealed class NexusPrioritySet
{
    private readonly Dictionary<string,NexusPriority> _items=new(StringComparer.Ordinal);
    public IReadOnlyCollection<NexusPriority> Items => _items.Values;
    public void Upsert(NexusPriority priority)
    {
        if (priority is null || string.IsNullOrWhiteSpace(priority.Id)) throw new ArgumentException("Priority is invalid.",nameof(priority));
        _items[priority.Id]=priority with { Weight=Math.Max(0,priority.Weight) };
    }
    public bool TryGet(string id,out NexusPriority priority)=>_items.TryGetValue(id,out priority!);
    public NexusPrioritySet Clone(){var c=new NexusPrioritySet();foreach(var x in _items.Values)c.Upsert(x);return c;}
}
public static class DefaultNexusPriorities
{
    public static NexusPrioritySet Create()
    {
        var s=new NexusPrioritySet();
        s.Upsert(new("toa.protection",1000,false,true));
        s.Upsert(new("toa.critical_orders",900,true));
        s.Upsert(new("systems.key",700));
        s.Upsert(new("world.global_threat",650));
        s.Upsert(new("secrets.preservation",500));
        s.Upsert(new("secondary_orders",300,true));
        return s;
    }
}
