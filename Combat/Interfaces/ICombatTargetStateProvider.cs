using Game.Combat.Core;
namespace Game.Combat.Interfaces;

public interface ICombatTargetStateProvider
{
    bool TryGetCombatState(string entityId, out CombatState state);
}
