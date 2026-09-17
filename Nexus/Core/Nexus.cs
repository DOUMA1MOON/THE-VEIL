namespace Game.Nexus.Core;
using Game.Nexus.AI;
using Game.Nexus.Communication;
using Game.Nexus.Decision;
using Game.Nexus.Events;
using Game.Nexus.Knowledge;
using Game.Nexus.Memory;
using Game.Nexus.Personality;
using Game.Nexus.Priorities;
using Game.Nexus.Protocols;
using Game.Nexus.Access;
using Game.Nexus.Save;

public sealed class Nexus : INexusSaveProvider
{
    public string Id { get; }
    public string ToaId { get; }
    public NexusStateData State { get; } = new();
    public NexusPersonalityProfile Personality { get; private set; }
    public NexusPrioritySet Priorities { get; private set; }
    public NexusProtocolRegistry Protocols { get; private set; }
    public NexusKnowledgeStore Knowledge { get; } = new();
    public NexusMemory Memory { get; } = new();
    public NexusAccessControl Access { get; } = new();
    public NexusCommunicationService Communication { get; }
    public NexusAI AI { get; }
    public INexusEventSink Events { get; }

    public Nexus(string id,string toaId,NexusPersonalityProfile? personality=null,NexusPrioritySet? priorities=null,
        NexusProtocolRegistry? protocols=null,INexusEventSink? events=null)
    {
        if(string.IsNullOrWhiteSpace(id))throw new ArgumentException("Nexus id required.",nameof(id));
        if(string.IsNullOrWhiteSpace(toaId))throw new ArgumentException("TOA id required.",nameof(toaId));
        Id=id;ToaId=toaId;Personality=(personality??new()).Validate();Priorities=priorities??DefaultNexusPriorities.Create();
        Protocols=protocols??DefaultNexusProtocols.Create();Events=events??new NexusEventBus();
        Communication=new NexusCommunicationService(ToaId);
        AI=new NexusAI(new NexusDecisionEngine(Priorities),Events);
    }
    public void Initialize()
    {
        var previous=State.State; State.Initialized=true; State.State=NexusState.Idle; State.Mode=NexusMode.Normal; State.Revision++;
        Events.Publish(new NexusInitializedEvent(DateTimeOffset.UtcNow));
        if(previous!=State.State)Events.Publish(new NexusStateChangedEvent(previous,State.State,DateTimeOffset.UtcNow));
    }
    public void SetMode(NexusMode mode)
    {
        if(State.Mode==mode)return;
        State.Mode=mode;State.Revision++;
    }
    public bool ActivateProtocol(string id)
    {
        if(!Protocols.TryGet(id,out var p)||!Protocols.Activate(id))return false;
        State.Revision++;Events.Publish(new NexusProtocolActivatedEvent(id,DateTimeOffset.UtcNow));return true;
    }
    public bool CompleteProtocol(string id)
    {
        if(!Protocols.TryGet(id,out var p)||!p.Complete())return false;
        State.Revision++;Events.Publish(new NexusProtocolCompletedEvent(id,DateTimeOffset.UtcNow));return true;
    }
    public bool ReceiveOrder(NexusOrder order)
    {
        if(!Communication.Receive(order))return false;
        State.Revision++;Events.Publish(new NexusOrderReceivedEvent(order.Id,DateTimeOffset.UtcNow));return true;
    }
    public NexusDecision Evaluate(NexusDecisionContext context)
    {
        State.State=NexusState.Processing;
        var d=AI.Evaluate(context);
        State.State=d.Action==NexusActionKind.None?NexusState.Idle:NexusState.Acting;
        State.Revision++;return d;
    }
    public void ObservePlayer(string playerId,NexusRelationToPlayer relation=NexusRelationToPlayer.Observed)
    {
        if(string.IsNullOrWhiteSpace(playerId))throw new ArgumentException("Player id required.",nameof(playerId));
        State.PlayerRelation=relation;State.Revision++;
        Memory.Remember(new NexusMemoryRecord($"player:{playerId}:{DateTimeOffset.UtcNow.Ticks}",NexusKnowledgeKind.Observation,playerId,"Player observed.",60,DateTimeOffset.UtcNow,Id));
        Events.Publish(new NexusPlayerObservedEvent(playerId,DateTimeOffset.UtcNow));
    }
    public bool DetectThreat(string threatId,float score)
    {
        if(string.IsNullOrWhiteSpace(threatId)||float.IsNaN(score)||float.IsInfinity(score))return false;
        var now=DateTimeOffset.UtcNow;
        Knowledge.Learn(new NexusKnowledgeRecord($"threat:{threatId}",NexusKnowledgeKind.Threat,threatId,Id,Math.Clamp((int)MathF.Round(score),0,100),Math.Clamp(score/100f,0,1),NexusTruthMode.Unknown,now));
        Memory.Remember(new NexusMemoryRecord($"threat:{threatId}:{now.Ticks}",NexusKnowledgeKind.Threat,threatId,"Threat detected.",Math.Clamp((int)MathF.Round(score),0,100),now,Id));
        Events.Publish(new NexusKnowledgeUpdatedEvent($"threat:{threatId}",now));
        Events.Publish(new NexusThreatDetectedEvent(threatId,score,now));
        if(string.Equals(threatId,ToaId,StringComparison.Ordinal)||score>=90f)
        {
            var activated=ActivateProtocol("protection");
            if(activated || Protocols.TryGet("protection",out var protection) && protection.State==NexusProtocolState.Active)
            {
                SetMode(NexusMode.Protection);
                Events.Publish(new NexusProtectionActivatedEvent(threatId,now));
            }
        }
        return true;
    }
    public NexusSaveData Capture()
    {
        var priorities=Priorities.Items.ToDictionary(x=>x.Id,x=>x.Weight,StringComparer.Ordinal);
        var access=new Dictionary<string,NexusAccessLevel>(Access.CaptureLevels(),StringComparer.Ordinal);
        return new(2,new NexusStateData{State=State.State,Mode=State.Mode,PlayerRelation=State.PlayerRelation,AccessLevel=State.AccessLevel,Initialized=State.Initialized,Revision=State.Revision},
            Protocols.Protocols.Select(x=>new NexusProtocolSaveData(x.Definition.Id,x.State)).ToList(),Knowledge.Records.ToList(),Memory.Records.ToList(),priorities,Access.CaptureRules(),Personality,Access.CaptureLevels());
    }
    public void Restore(NexusSaveData data)
    {
        if(data is null)throw new ArgumentNullException(nameof(data));
        if(data.Version is not (1 or 2))throw new InvalidOperationException($"Unsupported Nexus save version: {data.Version}.");
        State.State=data.State.State;State.Mode=data.State.Mode;State.PlayerRelation=data.State.PlayerRelation;State.AccessLevel=data.State.AccessLevel;
        State.Initialized=data.State.Initialized;State.Revision=data.State.Revision;
        foreach(var p in data.Protocols)if(Protocols.TryGet(p.Id,out var protocol))protocol.Restore(p.State);
        Knowledge.Restore(data.Knowledge);Memory.Restore(data.Memory);
        foreach(var p in data.Priorities)if(Priorities.TryGet(p.Key,out var old))Priorities.Upsert(old with {Weight=Math.Max(0,p.Value)});
        if(data.Version==1)
            Access.RestoreRules((data.AccessLevels??new Dictionary<string,NexusAccessLevel>()).Select(x=>new NexusAccessRule(x.Key,x.Value,x.Value==NexusAccessLevel.ToaLevel)));
        else
            Access.RestoreRules(data.AccessRules);
        if(data.Version>=2)Personality=data.Personality.Validate();
    }

}
