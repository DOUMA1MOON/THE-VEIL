namespace Game.Nexus.Integration.Combat;
using Game.Nexus.Interfaces;
using Game.Combat.Interfaces;
public sealed class NexusCombatIntegration:INexusCombatContext
{
    private readonly ICombatThreatProvider _threat;
    public NexusCombatIntegration(ICombatThreatProvider threat)=>_threat=threat??throw new ArgumentNullException(nameof(threat));
    public float GetThreat(string sourceId,string targetId)=>_threat.GetThreat(sourceId,targetId);
}
public sealed class NexusCombatEventBridge:IDisposable
{
    private readonly Game.Combat.Events.CombatEventBus _bus; private readonly Action<Game.Combat.Events.CombatEvent> _handler;
    private readonly Game.Nexus.Core.Nexus _nexus;
    public NexusCombatEventBridge(Game.Combat.Events.CombatEventBus bus,Game.Nexus.Core.Nexus nexus)
    { _bus=bus??throw new ArgumentNullException(nameof(bus));_nexus=nexus??throw new ArgumentNullException(nameof(nexus));_handler=OnEvent;_bus.Subscribe(_handler); }
    private void OnEvent(Game.Combat.Events.CombatEvent e)
    {
        if(e.TargetId==_nexus.ToaId && e.Type is Game.Combat.Events.CombatEventType.EnemyDetected or Game.Combat.Events.CombatEventType.DamageReceived)
            _nexus.DetectThreat(e.SourceId,Math.Max(50f,e.Value));
    }
    public void Dispose()=>_bus.Unsubscribe(_handler);
}
