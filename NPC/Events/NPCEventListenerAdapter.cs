using System;
using Game.NPC.Core;
using Game.NPC.Interfaces;
using Game.NPC.Relations;
namespace Game.NPC.Events;
public sealed class NPCEventListenerAdapter : INPCEventListener
{
    private readonly NPCController _npc;
    public NPCEventListenerAdapter(NPCController npc)=>_npc=npc??throw new ArgumentNullException(nameof(npc));
    public void OnWorldEvent(NPCWorldEvent worldEvent)
    {
        if(worldEvent is null)return;
        _npc.Remember(new NPCMemoryEvent(worldEvent.EventId,DateTimeOffset.UtcNow,worldEvent.Importance,worldEvent.SourceId,worldEvent.PayloadKey??worldEvent.Category));
        if(worldEvent.Category.Equals(NPCEventCategories.Danger,StringComparison.OrdinalIgnoreCase))_npc.Needs.SetSafety(0f);
    }
}
