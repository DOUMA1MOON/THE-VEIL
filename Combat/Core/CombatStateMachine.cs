using System;
using System.Collections.Generic;

namespace Game.Combat.Core;

public sealed class CombatStateMachine
{
    private readonly Dictionary<CombatState, HashSet<CombatState>> _transitions = new();
    private bool _transitionsSealed;
    public CombatState CurrentState { get; private set; } = CombatState.Idle;
    public event Action<CombatState, CombatState>? StateChanged;

    public CombatStateMachine(Action<CombatStateMachine>? configure = null)
    {
        foreach (CombatState state in Enum.GetValues<CombatState>()) _transitions[state] = new HashSet<CombatState>();
        AllowAll(CombatState.Idle, CombatState.Combat, CombatState.SearchingTarget, CombatState.PreparingAttack, CombatState.Blocking, CombatState.Dodging, CombatState.Injured, CombatState.Fleeing, CombatState.Disabled);
        AllowAll(CombatState.Combat, CombatState.Idle, CombatState.SearchingTarget, CombatState.PreparingAttack, CombatState.Blocking, CombatState.Dodging, CombatState.Recovering, CombatState.Stunned, CombatState.KnockedDown, CombatState.Injured, CombatState.Fleeing, CombatState.Dead, CombatState.Disabled);
        AllowAll(CombatState.SearchingTarget, CombatState.Combat, CombatState.PreparingAttack, CombatState.Fleeing, CombatState.Idle, CombatState.Dead, CombatState.Disabled);
        AllowAll(CombatState.PreparingAttack, CombatState.Attacking, CombatState.Blocking, CombatState.Dodging, CombatState.Recovering, CombatState.Stunned, CombatState.KnockedDown, CombatState.Dead, CombatState.Disabled);
        AllowAll(CombatState.Attacking, CombatState.Recovering, CombatState.Stunned, CombatState.KnockedDown, CombatState.Injured, CombatState.Dead, CombatState.Disabled);
        AllowAll(CombatState.Recovering, CombatState.Combat, CombatState.Idle, CombatState.SearchingTarget, CombatState.PreparingAttack, CombatState.Blocking, CombatState.Dodging, CombatState.Stunned, CombatState.KnockedDown, CombatState.Dead, CombatState.Disabled);
        AllowAll(CombatState.Blocking, CombatState.Combat, CombatState.PreparingAttack, CombatState.Attacking, CombatState.Dodging, CombatState.Recovering, CombatState.Stunned, CombatState.Dead, CombatState.Disabled);
        AllowAll(CombatState.Dodging, CombatState.Combat, CombatState.PreparingAttack, CombatState.Recovering, CombatState.Stunned, CombatState.KnockedDown, CombatState.Dead, CombatState.Disabled);
        AllowAll(CombatState.Stunned, CombatState.Combat, CombatState.Recovering, CombatState.KnockedDown, CombatState.Injured, CombatState.Dead, CombatState.Disabled);
        AllowAll(CombatState.KnockedDown, CombatState.Recovering, CombatState.Injured, CombatState.Dead, CombatState.Disabled);
        AllowAll(CombatState.Injured, CombatState.Combat, CombatState.PreparingAttack, CombatState.Blocking, CombatState.Dodging, CombatState.Recovering, CombatState.KnockedDown, CombatState.Dead, CombatState.Disabled);
        AllowAll(CombatState.Fleeing, CombatState.Combat, CombatState.SearchingTarget, CombatState.Idle, CombatState.Injured, CombatState.Dead, CombatState.Disabled);
        _transitions[CombatState.Dead].Add(CombatState.Disabled);
        configure?.Invoke(this);
        SealTransitions();
    }

    private void AllowAll(CombatState from, params CombatState[] to) => _transitions[from].UnionWith(to);
    public void Allow(CombatState from, CombatState to)
    {
        if (_transitionsSealed) throw new InvalidOperationException("Combat state transitions are sealed.");
        if (from is CombatState.Dead or CombatState.Disabled)
        {
            if (from == CombatState.Dead && to == CombatState.Disabled) _transitions[from].Add(to);
            return;
        }
        if (to == CombatState.Idle && from == CombatState.Dead) return;
        _transitions[from].Add(to);
    }
    internal void SealTransitions() => _transitionsSealed = true;
    public bool TransitionsSealed => _transitionsSealed;

    /// <summary>Checks whether the current state can transition to the requested state.</summary>
    public bool CanTransition(CombatState next) => CurrentState == next || _transitions[CurrentState].Contains(next);

    public bool TrySet(CombatState next)
    {
        if (CurrentState == next) return true;
        if (!CanTransition(next)) return false;
        var old = CurrentState;
        CurrentState = next;
        StateChanged?.Invoke(old, next);
        return true;
    }

    internal void Force(CombatState next)
    {
        if (CurrentState == next) return;
        if (CurrentState is CombatState.Dead or CombatState.Disabled)
        {
            if (!(CurrentState == CombatState.Dead && next == CombatState.Disabled)) return;
        }
        var old = CurrentState;
        CurrentState = next;
        StateChanged?.Invoke(old, next);
    }
}
