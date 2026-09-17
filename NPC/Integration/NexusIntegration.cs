using System;
using Game.NPC.Interfaces;
namespace Game.NPC.Integration;
public sealed class NexusIntegration : INPCEventListener
{
    private readonly INPCEventListener _listener;
    public NexusIntegration(INPCEventListener listener)=>_listener=listener??throw new ArgumentNullException(nameof(listener));
    public void OnWorldEvent(NPCWorldEvent worldEvent)=>_listener.OnWorldEvent(worldEvent);
}
