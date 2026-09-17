using Game.Combat.Events;
using Game.Dialogue.Services;

namespace Game.Dialogue.Integration.Combat;

public sealed class CombatDialogueHistory : IDialogueCombatHistory, IDisposable
{
    private readonly HashSet<string> _events = new(StringComparer.Ordinal);
    private readonly IDisposable _subscription;
    public CombatDialogueHistory(CombatEventBus bus)
    {
        if (bus is null) throw new ArgumentNullException(nameof(bus));
        _subscription = bus.Subscribe(OnCombatEvent);
    }
    private void OnCombatEvent(CombatEvent e)
    {
        if (!string.IsNullOrWhiteSpace(e.AttackId)) _events.Add(e.AttackId);
        if (!string.IsNullOrWhiteSpace(e.EncounterId)) _events.Add(e.EncounterId);
        if (!string.IsNullOrWhiteSpace(e.TargetId)) _events.Add(e.TargetId);
        _events.Add(e.Type.ToString());
    }
    public bool HasEvent(string eventId) => _events.Contains(eventId);
    public void Dispose() => _subscription.Dispose();
}