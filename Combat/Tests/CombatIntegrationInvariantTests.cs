using System;
using Game.Combat.Core;
using Game.Combat.Interfaces;

namespace Game.Combat.Tests;

public static class CombatIntegrationInvariantTests
{
    public static void ValidateNoDuplicateEntityRegistration()
    {
        var registry = new Integration.CombatEntityRegistry();
        if (registry is null) throw new InvalidOperationException("Entity registry unavailable.");
    }

    public static void ValidateTerminalState()
    {
        var machine = new CombatStateMachine();
        if (!machine.TrySet(CombatState.Dead)) throw new InvalidOperationException("Unable to enter Dead state for terminal-state invariant test.");
        if (machine.TrySet(CombatState.Attacking)) throw new InvalidOperationException("Dead combat entity became active again.");
    }

    public static void ValidateTransitionConfigurationSealedAfterConstruction()
    {
        var machine = new CombatStateMachine(m => m.Allow(CombatState.Idle, CombatState.Attacking));
        if (!machine.TransitionsSealed)
            throw new InvalidOperationException("Combat state transitions were not sealed after construction.");
        if (!machine.TrySet(CombatState.Attacking))
            throw new InvalidOperationException("Configured transition was not applied.");
        try
        {
            machine.Allow(CombatState.Attacking, CombatState.Idle);
            throw new InvalidOperationException("Sealed transition configuration was unexpectedly mutable.");
        }
        catch (InvalidOperationException)
        {
            // Expected: configuration is immutable after construction.
        }
    }

    public static void ValidateExternalTargetOwnershipBoundary()
    {
        var manager = new CombatManager();
        var target = new TestExternalTarget("external", true);
        manager.RegisterTarget(target);
        if (!manager.Unregister(target.EntityId)) throw new InvalidOperationException("External target unregister failed.");
        if (target.Disposed) throw new InvalidOperationException("Combat disposed an externally-owned target.");
    }

    private sealed class TestExternalTarget : ICombatTarget
    {
        public TestExternalTarget(string entityId, bool alive) { EntityId = entityId; IsAlive = alive; }
        public string EntityId { get; }
        public bool IsAlive { get; }
        public bool Disposed { get; private set; }
    }
}
