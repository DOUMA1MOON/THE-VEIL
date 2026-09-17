using System;
using Game.Combat.Events;

namespace Game.Combat.Integration;

public sealed class EventIntegrationHub : IDisposable
{
    private readonly CombatEventBus _bus;
    private readonly ICombatQuestSink? _quest;
    private readonly ICombatUiSink? _ui;
    private readonly Action<CombatEvent>? _audio;
    private readonly Action<CombatEvent>? _animation;
    private bool _disposed;

    public EventIntegrationHub(CombatEventBus bus, ICombatQuestSink? quest = null, ICombatUiSink? ui = null,
        Action<CombatEvent>? audio = null, Action<CombatEvent>? animation = null)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus)); _quest = quest; _ui = ui; _audio = audio; _animation = animation;
        _bus.Subscribe(Forward);
    }

    private void Forward(CombatEvent e)
    {
        if (_disposed) return;
        _quest?.OnCombatEvent(e); _ui?.OnCombatEvent(e); _audio?.Invoke(e); _animation?.Invoke(e);
    }

    public void Dispose() { if (_disposed) return; _disposed = true; _bus.Unsubscribe(Forward); }
}
