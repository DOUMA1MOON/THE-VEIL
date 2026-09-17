using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Combat.Events;

public sealed class CombatEventBus
{
    private readonly HashSet<Action<CombatEvent>> _handlers = new();
    public int SubscriberCount => _handlers.Count;
    public IDisposable Subscribe(Action<CombatEvent> handler)
    {
        if (handler is null) throw new ArgumentNullException(nameof(handler));
        _handlers.Add(handler);
        return new Subscription(this, handler);
    }
    public void Unsubscribe(Action<CombatEvent> handler) { if (handler is not null) _handlers.Remove(handler); }
    public void Publish(CombatEvent e)
    {
        foreach (var handler in _handlers.ToArray())
        {
            try { handler(e); }
            catch { /* Event delivery is observational; one subscriber cannot break combat state progression. */ }
        }
    }
    private sealed class Subscription : IDisposable
    {
        private CombatEventBus? _owner; private readonly Action<CombatEvent> _handler;
        public Subscription(CombatEventBus owner, Action<CombatEvent> handler) { _owner = owner; _handler = handler; }
        public void Dispose() { _owner?.Unsubscribe(_handler); _owner = null; }
    }
}
