using System;
using System.Collections.Generic;
using Game.Combat.Data;
using Game.Combat.Events;
using Game.Combat.Interfaces;

namespace Game.Combat.Core;

public sealed class CombatManager : ICombatTargetLookup, ICombatTargetStateProvider
{
    private readonly Dictionary<string, CombatController> _controllers = new();
    private readonly Dictionary<string, ICombatTarget> _targets = new();
    private readonly Dictionary<string, ICombatLifecycleReceiver> _lifecycle = new();
    private readonly Dictionary<string, ICombatTargetStateProvider> _externalStates = new();
    private readonly Dictionary<string, Action<CombatState>> _stateSubscriptions = new();
    private readonly Dictionary<string, ICombatStateChangeNotifier> _stateNotifiers = new();
    private readonly HashSet<string> _deathEventsEmitted = new();
    private readonly Dictionary<string, PendingDeath> _pendingDeaths = new();
    private Game.Combat.Integration.ICombatStoryRules? _story;
    public CombatEventBus Events { get; }
    public CombatSimulationScheduler Simulation { get; } = new();
    public CombatManager(CombatEventBus? events = null, Game.Combat.Integration.ICombatStoryRules? story = null)
    {
        Events = events ?? new CombatEventBus();
        _story = story;
    }

    public void SetStoryRules(Game.Combat.Integration.ICombatStoryRules? story) => _story = story;

    public CombatController Register(string entityId, CombatDefinition? definition = null)
    {
        if (string.IsNullOrWhiteSpace(entityId)) throw new ArgumentException("Entity ID is required.", nameof(entityId));
        if (_controllers.ContainsKey(entityId))
            throw new InvalidOperationException($"Combat controller '{entityId}' is already registered. Unregister it before registering a replacement.");
        var controller = new CombatController(entityId, definition);
        _controllers.Add(entityId, controller);
        return controller;
    }

    public void RegisterTarget(ICombatTarget target, ICombatTargetStateProvider? stateProvider = null)
    {
        if (target is null) throw new ArgumentNullException(nameof(target));
        if (string.IsNullOrWhiteSpace(target.EntityId)) throw new ArgumentException("Entity ID is required.", nameof(target));
        if (_targets.ContainsKey(target.EntityId))
            throw new InvalidOperationException($"Combat target '{target.EntityId}' is already registered. Unregister it before replacing the binding.");
        if (_controllers.ContainsKey(target.EntityId))
            throw new InvalidOperationException($"Combat controller '{target.EntityId}' already exists without a target binding. Repair registration before retrying.");

        _targets.Add(target.EntityId, target);
        try
        {
            Register(target.EntityId);
            if (target is ICombatLifecycleReceiver receiver) _lifecycle[target.EntityId] = receiver;
            if (stateProvider is not null) _externalStates[target.EntityId] = stateProvider;
            else if (target is ICombatTargetStateProvider targetState) _externalStates[target.EntityId] = targetState;
            if (target is ICombatStateChangeNotifier notifier)
            {
                Action<CombatState> handler = state => ApplyAuthoritativeState(target.EntityId, state);
                _stateSubscriptions.Add(target.EntityId, handler);
                _stateNotifiers.Add(target.EntityId, notifier);
                notifier.CombatStateChanged += handler;
                if (_externalStates.TryGetValue(target.EntityId, out var initialState) && initialState.TryGetCombatState(target.EntityId, out var state))
                    ApplyAuthoritativeState(target.EntityId, state);
            }
        }
        catch
        {
            if (_stateSubscriptions.Remove(target.EntityId, out var failedHandler) && _stateNotifiers.Remove(target.EntityId, out var failedNotifier))
                failedNotifier.CombatStateChanged -= failedHandler;
            else
                _stateNotifiers.Remove(target.EntityId);
            _lifecycle.Remove(target.EntityId);
            _externalStates.Remove(target.EntityId);
            Simulation.Remove(target.EntityId);
            _controllers.Remove(target.EntityId);
            _targets.Remove(target.EntityId);
            // Combat does not own the authoritative target lifecycle.
            // Event subscriptions were detached above; the caller retains ownership.
            throw;
        }
    }
    public void RegisterLifecycle(string entityId, ICombatLifecycleReceiver receiver)
    {
        if (string.IsNullOrWhiteSpace(entityId)) throw new ArgumentException("Entity ID is required.", nameof(entityId));
        if (receiver is null) throw new ArgumentNullException(nameof(receiver));
        if (_lifecycle.ContainsKey(entityId))
            throw new InvalidOperationException($"Combat lifecycle '{entityId}' is already registered. Unregister it before replacing the binding.");
        _lifecycle.Add(entityId, receiver);
    }
    public bool Unregister(string entityId)
    {
        if (string.IsNullOrWhiteSpace(entityId)) return false;
        var removed = false;
        // Reconcile an already-authoritative death before detaching the binding.
        // This closes the Death ↔ Unregister ordering hole without requiring Combat to own
        // the authoritative Character/NPC lifecycle.
        if (_targets.TryGetValue(entityId, out var currentTarget) && !currentTarget.IsAlive)
            ResolveTargetDeath(entityId, null, CombatClock.ResolveTimestamp(0), authoritativeConfirmed: true);

        if (_controllers.TryGetValue(entityId, out var existingController) && !string.IsNullOrWhiteSpace(existingController.EncounterId))
            FinalizeTerminalEncounter(entityId, CombatOutcome.Interrupted, CombatClock.ResolveTimestamp(0), null, null);
        if (_targets.Remove(entityId, out var target))
        {
            if (_stateSubscriptions.Remove(entityId, out var handler) && _stateNotifiers.Remove(entityId, out var notifier)) notifier.CombatStateChanged -= handler;
            else _stateNotifiers.Remove(entityId);
            // Only explicitly owned Combat bindings are disposed here.
            // Plain external ICombatTarget instances are never disposed by Combat.
            if (target is ICombatOwnedTargetBinding ownedBinding)
                ownedBinding.Dispose();
            removed = true;
        }
        else
        {
            _stateSubscriptions.Remove(entityId);
            _stateNotifiers.Remove(entityId);
        }
        _lifecycle.Remove(entityId);
        _externalStates.Remove(entityId);
        Simulation.Remove(entityId);
        _deathEventsEmitted.Remove(entityId);
        _pendingDeaths.Remove(entityId);
        removed |= _controllers.Remove(entityId);
        return removed;
    }
    public bool TryGetTarget(string entityId, out ICombatTarget target) => _targets.TryGetValue(entityId, out target!);
    public bool IsNpc(string entityId) => _targets.TryGetValue(entityId, out var target) && target is ICombatNpcEntity;
    public bool TryGet(string entityId, out CombatController controller) => _controllers.TryGetValue(entityId, out controller!);
    public bool TryGetCombatState(string entityId, out CombatState state) { if (_externalStates.TryGetValue(entityId, out var external) && external.TryGetCombatState(entityId, out state)) return true; if (_controllers.TryGetValue(entityId, out var c)) { state = c.StateMachine.CurrentState; return true; } state = CombatState.Idle; return false; }
    public IReadOnlyCollection<CombatController> Controllers => _controllers.Values;

    private void ApplyAuthoritativeState(string entityId, CombatState state)
    {
        if (!_controllers.TryGetValue(entityId, out var controller)) return;
        switch (state)
        {
            case CombatState.Dead:
                controller.ForceState(CombatState.Dead);
                ResolveTargetDeath(entityId, null, CombatClock.ResolveTimestamp(0), authoritativeConfirmed: true);
                break;
            case CombatState.Disabled:
                controller.ForceState(CombatState.Disabled);
                FinalizeTerminalEncounter(entityId, CombatOutcome.Interrupted, CombatClock.ResolveTimestamp(0), null, null);
                break;
            case CombatState.Stunned:
                if (controller.StateMachine.CanTransition(CombatState.Stunned)) controller.SetState(CombatState.Stunned);
                break;
            case CombatState.Injured:
                if (controller.StateMachine.CurrentState is not CombatState.Dead and not CombatState.Disabled) controller.SetState(CombatState.Injured);
                break;
            case CombatState.Combat:
            case CombatState.Fleeing:
            case CombatState.Idle:
                if (state == CombatState.Combat && !controller.InCombat && controller.StateMachine.CanTransition(CombatState.Combat)) controller.SetState(CombatState.Combat);
                else if (state == CombatState.Fleeing && controller.StateMachine.CurrentState is not CombatState.Dead and not CombatState.Disabled) controller.SetState(CombatState.Fleeing);
                break;
        }
    }

    /// <summary>Single owner of target-death events and terminal encounter reconciliation.</summary>
    internal bool ResolveTargetDeath(string targetId, string? sourceId, long timestamp, bool authoritativeConfirmed = false)
    {
        var now = CombatClock.ResolveTimestamp(timestamp);
        if (!_targets.TryGetValue(targetId, out var target)) return false;
        // A lethal combat result is only a pending claim until the authoritative
        // Character/NPC module confirms death. The pending source is reconciled
        // when the authoritative Dead event arrives.
        if (!authoritativeConfirmed && target.IsAlive)
        {
            _pendingDeaths[targetId] = new PendingDeath(sourceId, now);
            return false;
        }
        if (authoritativeConfirmed && _pendingDeaths.TryGetValue(targetId, out var pending))
        {
            sourceId ??= pending.SourceId;
            if (timestamp == 0) now = pending.Timestamp;
            _pendingDeaths.Remove(targetId);
        }
        if (_controllers.TryGetValue(targetId, out var targetController))
            targetController.ForceState(CombatState.Dead);

        var firstDeath = _deathEventsEmitted.Add(targetId);
        var targetEncounterWasActive = _controllers.TryGetValue(targetId, out var tc) && tc.InCombat;
        if (firstDeath)
        {
            Events.Publish(new(CombatEventType.Death, sourceId ?? targetId, targetId, Timestamp: now,
                Reason: "authoritative_target_death", EncounterId: targetController?.EncounterId));
            Events.Publish(new(CombatEventType.EnemyDefeated, sourceId ?? targetId, targetId, Timestamp: now));
            if (IsNpc(targetId)) Events.Publish(new(CombatEventType.NPCDefeated, sourceId ?? targetId, targetId, Timestamp: now));
        }

        if (targetEncounterWasActive)
            FinalizeTerminalEncounter(targetId, CombatOutcome.Defeat, now, sourceId, targetId);

        if (!string.IsNullOrWhiteSpace(sourceId) && sourceId != targetId && _controllers.TryGetValue(sourceId, out var attacker) && attacker.InCombat)
            EndCombat(sourceId, targetId, now, CombatOutcome.Victory);

        return true;
    }

    private void FinalizeTerminalEncounter(string entityId, CombatOutcome outcome, long timestamp, string? sourceId, string? targetId)
    {
        if (!_controllers.TryGetValue(entityId, out var controller) || string.IsNullOrWhiteSpace(controller.EncounterId)) return;
        var encounterId = controller.EncounterId;
        _lifecycle.TryGetValue(entityId, out var receiver);
        receiver?.OnCombatEnded(targetId);
        Events.Publish(new(CombatEventType.CombatEnded, entityId, Timestamp: CombatClock.ResolveTimestamp(timestamp), Reason: outcome.ToString(), Outcome: outcome, EncounterId: encounterId));
        if (outcome != CombatOutcome.Interrupted)
            Events.Publish(new(CombatEventType.CombatCompleted, entityId, Timestamp: CombatClock.ResolveTimestamp(timestamp), Reason: outcome.ToString(), Outcome: outcome, EncounterId: encounterId));
        controller.EndEncounter();
    }

    public bool CanBeginCombat(string entityId)
        => _controllers.TryGetValue(entityId, out var controller) && controller.StateMachine.CurrentState is not CombatState.Dead and not CombatState.Disabled;

    public bool BeginCombat(string entityId, string? targetId = null, long timestamp = 0)
    {
        var now = CombatClock.ResolveTimestamp(timestamp);
        if (!CanBeginCombat(entityId)) return false;
        if (!string.IsNullOrWhiteSpace(targetId))
        {
            if (string.Equals(entityId, targetId, StringComparison.Ordinal)) return false;
            if (!_targets.TryGetValue(targetId, out var target) || !target.IsAlive) return false;
            if (_controllers.TryGetValue(targetId, out var targetController) && targetController.StateMachine.CurrentState is CombatState.Dead or CombatState.Disabled) return false;
        }
        var controller = _controllers[entityId];
        if (controller.InCombat) return true;
        if (!controller.SetState(CombatState.Combat)) return false;
        var encounterId = controller.BeginEncounter();
        _lifecycle.TryGetValue(entityId, out var receiver); receiver?.OnCombatStarted(targetId);
        Events.Publish(new(CombatEventType.CombatStarted, entityId, targetId, Timestamp: now, EncounterId: encounterId)); return true;
    }

    public bool EndCombat(string entityId, string? targetId = null, long timestamp = 0, CombatOutcome outcome = CombatOutcome.Interrupted)
    {
        var now = CombatClock.ResolveTimestamp(timestamp);
        if (!TryGet(entityId, out var controller)) return false;
        if (!controller.InCombat || controller.StateMachine.CurrentState is CombatState.Dead or CombatState.Disabled) return false;
        if (outcome is CombatOutcome.Victory or CombatOutcome.Defeat)
        {
            if (string.IsNullOrWhiteSpace(targetId)) return false;
            if (!_targets.TryGetValue(targetId, out var target) || !target.IsAlive && outcome == CombatOutcome.Victory) return false;
            if (_controllers.TryGetValue(targetId, out var targetController) && targetController.StateMachine.CurrentState is CombatState.Dead or CombatState.Disabled)
            {
                if (outcome == CombatOutcome.Victory && targetController.StateMachine.CurrentState != CombatState.Dead) return false;
            }
        }
        if (controller.StateMachine.CurrentState is not (CombatState.Dead or CombatState.Disabled))
        {
            if (!controller.SetState(CombatState.Recovering)) return false;
            if (!controller.SetState(CombatState.Idle)) return false;
        }
        var encounterId = controller.EncounterId;
        _lifecycle.TryGetValue(entityId, out var receiver); receiver?.OnCombatEnded(targetId);
        Events.Publish(new(CombatEventType.CombatEnded, entityId, targetId, Timestamp: now, Reason: outcome.ToString(), Outcome: outcome, EncounterId: encounterId));
        if (outcome is not CombatOutcome.Interrupted)
            Events.Publish(new(CombatEventType.CombatCompleted, entityId, targetId, Timestamp: now, Reason: outcome.ToString(), Outcome: outcome, EncounterId: encounterId));
        controller.EndEncounter();
        if (outcome == CombatOutcome.Victory && _story is not null) _story.OnCombatOutcome(entityId, targetId, true);
        else if (outcome == CombatOutcome.Defeat && _story is not null) _story.OnCombatOutcome(entityId, targetId, false);
        return true;
    }

    /// <summary>Aborts a failed attack without emitting a completed combat lifecycle.</summary>
    public void AbortAttack(string entityId, string? targetId, long timestamp)
    {
        var now = CombatClock.ResolveTimestamp(timestamp);
        if (!TryGet(entityId, out var controller)) return;
        if (!controller.InCombat || controller.StateMachine.CurrentState is CombatState.Dead or CombatState.Disabled) return;
        controller.SetState(CombatState.Recovering); controller.SetState(CombatState.Idle);
        var encounterId = controller.EncounterId;
        _lifecycle.TryGetValue(entityId, out var receiver); receiver?.OnCombatEnded(targetId);
        Events.Publish(new(CombatEventType.CombatAborted, entityId, targetId, Timestamp: now, Outcome: CombatOutcome.Interrupted, EncounterId: encounterId));
        controller.EndEncounter();
    }
}

public enum CombatOutcome { Victory, Defeat, Escape, Interrupted, Scripted }

internal readonly record struct PendingDeath(string? SourceId, long Timestamp);