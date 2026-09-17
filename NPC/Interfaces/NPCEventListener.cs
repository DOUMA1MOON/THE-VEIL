namespace Game.NPC.Interfaces;

public interface INPCEventListener
{
    void OnWorldEvent(NPCWorldEvent worldEvent);
}

public sealed record NPCWorldEvent(string EventId,string SourceId,string Category,int Importance,string? PayloadKey=null);
