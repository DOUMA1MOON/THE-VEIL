using System;
using System.Collections.Generic;
using Game.NPC.Core;

namespace Game.NPC.AI;

public sealed class NPCStateMachine
{
    private sealed record Transition(NPCState To, Func<bool>? Condition);
    private readonly Dictionary<NPCState, List<Transition>> _transitions = new();

    public NPCState CurrentState { get; private set; } = NPCState.Idle;
    public event Action<NPCState, NPCState>? StateChanged;

    public void Allow(NPCState from, NPCState to, Func<bool>? condition = null)
    {
        if (!_transitions.TryGetValue(from, out var list))
            _transitions[from] = list = new List<Transition>();
        if (list.Exists(x => x.To == to && condition is null && x.Condition is null)) return;
        list.Add(new Transition(to, condition));
    }

    public bool TryTransition(NPCState next)
    {
        if (CurrentState == next) return true;
        if (!_transitions.TryGetValue(CurrentState, out var list)) return false;
        foreach (var transition in list)
        {
            if (transition.To != next) continue;
            if (transition.Condition?.Invoke() ?? true)
            {
                var previous = CurrentState;
                CurrentState = next;
                StateChanged?.Invoke(previous, next);
                return true;
            }
        }
        return false;
    }

    public void Force(NPCState state)
    {
        if (CurrentState == state) return;
        var previous = CurrentState;
        CurrentState = state;
        StateChanged?.Invoke(previous, state);
    }

    public void Clear() => _transitions.Clear();
}
