using Game.NPC.Interfaces;

namespace Game.NPC.Events;

public interface INPCWorldEventRouter
{
    void Dispatch(NPCWorldEvent worldEvent, IEnumerable<INPCEventListener> listeners);
}
public sealed class NPCWorldEventRouter : INPCWorldEventRouter
{
    public void Dispatch(NPCWorldEvent worldEvent, IEnumerable<INPCEventListener> listeners)
    {
        foreach (var listener in listeners) listener.OnWorldEvent(worldEvent);
    }
}
