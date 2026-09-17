using System;
namespace Game.Inventory.Core;
public sealed class InventoryEventBus
{
    public event Action<InventoryEvent>? Published;
    public void Publish(InventoryEvent e)
    {
        var handlers=Published;
        if(handlers is null)return;
        foreach(Action<InventoryEvent> handler in handlers.GetInvocationList())
        {
            try { handler(e); }
            catch { /* Event delivery is observational; subscriber failure never changes mutation success. */ }
        }
    }
}
