namespace Game.Combat.Interfaces;

public interface ICombatLifecycleReceiver
{
    void OnCombatStarted(string? targetId);
    void OnCombatEnded(string? targetId);
}
