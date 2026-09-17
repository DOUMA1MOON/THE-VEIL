using System;
using Game.Combat.Data;
using Game.Combat.Events;

namespace Game.Combat.Core;

public sealed class CombatController
{
    public string EntityId { get; }
    public CombatStateMachine StateMachine { get; }
    public CombatStats Stats { get; } = new();
    public CombatDefinition? Definition { get; private set; }
    public bool InCombat => StateMachine.CurrentState is not CombatState.Idle and not CombatState.Disabled and not CombatState.Dead;
    public string? EncounterId { get; private set; }
    public event Action<CombatState>? StateChanged;

    public CombatController(string entityId, CombatDefinition? definition = null, Action<CombatStateMachine>? configureTransitions = null)
    {
        if (string.IsNullOrWhiteSpace(entityId)) throw new ArgumentException("Entity ID is required.", nameof(entityId));
        EntityId = entityId; Definition = definition;
        StateMachine = new CombatStateMachine(configureTransitions);
        StateMachine.StateChanged += OnStateMachineChanged;
        StateMachine.SealTransitions();
    }
    private void OnStateMachineChanged(CombatState _, CombatState next) => StateChanged?.Invoke(next);
    public void SetDefinition(CombatDefinition definition) => Definition = definition ?? throw new ArgumentNullException(nameof(definition));
    internal string BeginEncounter() => EncounterId ??= Guid.NewGuid().ToString("N");
    internal void EndEncounter() => EncounterId = null;
    public bool SetState(CombatState state)
    {
        if (StateMachine.CurrentState == state) return true;
        if (StateMachine.CurrentState is CombatState.Dead or CombatState.Disabled)
            return state == CombatState.Disabled && StateMachine.CurrentState == CombatState.Dead ? StateMachine.TrySet(state) : false;
        return StateMachine.TrySet(state);
    }
    internal bool EnsureOperationalState(CombatState state)
    {
        if (SetState(state)) return true;
        return false;
    }
    internal void ForceState(CombatState state)
    {
        if (StateMachine.CurrentState == CombatState.Disabled) return;
        if (StateMachine.CurrentState == CombatState.Dead && state != CombatState.Disabled) return;
        StateMachine.Force(state);
    }
}
