namespace Game.Nexus.Protocols;
using Game.Nexus.Core;
public sealed record NexusProtocolDefinition(string Id, IReadOnlyList<string> PriorityIds, IReadOnlyList<string>? ConflictsWith = null);
public sealed class NexusProtocol
{
    public NexusProtocolDefinition Definition { get; }
    public NexusProtocolState State { get; private set; } = NexusProtocolState.Inactive;
    public NexusProtocol(NexusProtocolDefinition definition)=>Definition=definition??throw new ArgumentNullException(nameof(definition));
    public bool Activate(){if(State is NexusProtocolState.Completed) return false; State=NexusProtocolState.Active; return true;}
    public bool Suspend(){if(State!=NexusProtocolState.Active)return false;State=NexusProtocolState.Suspended;return true;}
    public bool Complete(){if(State!=NexusProtocolState.Active)return false;State=NexusProtocolState.Completed;return true;}
    public bool Fail(){if(State is NexusProtocolState.Completed)return false;State=NexusProtocolState.Failed;return true;}
    public void Restore(NexusProtocolState state)=>State=state;
}
public sealed class NexusProtocolRegistry
{
    private readonly Dictionary<string,NexusProtocol> _items=new(StringComparer.Ordinal);
    public IReadOnlyCollection<NexusProtocol> Protocols=>_items.Values;
    public void Register(NexusProtocolDefinition d){if(string.IsNullOrWhiteSpace(d.Id))throw new ArgumentException("Protocol id required."); if(_items.ContainsKey(d.Id))throw new InvalidOperationException($"Protocol '{d.Id}' already registered.");_items[d.Id]=new NexusProtocol(d);}
    public bool TryGet(string id,out NexusProtocol p)=>_items.TryGetValue(id,out p!);
    public bool Activate(string id)
    {
        if(!_items.TryGetValue(id,out var target))return false;
        var conflicts=target.Definition.ConflictsWith??Array.Empty<string>();
        if(_items.Values.Any(x=>x.State==NexusProtocolState.Active && (conflicts.Contains(x.Definition.Id,StringComparer.Ordinal) || (x.Definition.ConflictsWith?.Contains(target.Definition.Id,StringComparer.Ordinal) ?? false))))return false;
        return target.Activate();
    }
}
public static class DefaultNexusProtocols
{
    public static NexusProtocolRegistry Create()
    {
        var r=new NexusProtocolRegistry();
        foreach(var x in new[]{
            new NexusProtocolDefinition("protection",new[]{"toa.protection"}),
            new NexusProtocolDefinition("containment",new[]{"world.global_threat","systems.key"}),
            new NexusProtocolDefinition("observation",new[]{"secrets.preservation"}),
            new NexusProtocolDefinition("investigation",new[]{"world.global_threat"}),
            new NexusProtocolDefinition("emergency",new[]{"toa.protection","world.global_threat"},new[]{"corporate"}),
            new NexusProtocolDefinition("communication",new[]{"toa.critical_orders"}),
            new NexusProtocolDefinition("corporate",new[]{"systems.key"},new[]{"emergency"}),
            new NexusProtocolDefinition("world_threat",new[]{"world.global_threat","secrets.preservation"})
        }) r.Register(x);
        return r;
    }
}
