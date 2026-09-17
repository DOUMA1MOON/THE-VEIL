using System;
using Game.Characters.Core;
using Game.NPC.AI;
using Game.NPC.Data;
using Game.NPC.Relations;
using Game.NPC.Schedule;
using Game.NPC.Interfaces;

namespace Game.NPC.Core;

public sealed class NPCController
{
    public NPCData Data { get; }
    public Character Character { get; }
    public NPCState State { get; private set; } = NPCState.Idle;
    public NPCBehavior Behavior { get; }
    public NPCNeeds Needs { get; }
    public NPCPerception Perception { get; }
    public NPCRelationship PlayerRelationship { get; }
    public NPCMemory Memory { get; }
    public NPCScheduleManager ScheduleManager { get; } = new();
    public NPCScheduleEntry? LastScheduledActivity { get; private set; }
    public string? RestoredScheduleActivity { get; private set; }
    public string? RestoredScheduleDestinationId { get; private set; }
    public NPCStateMachine StateMachine { get; } = new();
    public NPCState? PendingArrivalState { get; private set; }
    public NPCSimulationLevel SimulationLevel { get; private set; } = NPCSimulationLevel.Full;
    private readonly INPCWorldProvider? _world;

    public event Action<NPCState>? StateChanged;
    public event Action<NPCSimulationLevel>? SimulationLevelChanged;
    public event Action<NPCMemoryEvent>? MemoryAdded;
    public event Action<NPCDecision>? DecisionApplied;
    public event Action<NPCNeedAction>? NeedActionCompleted;

    public NPCController(NPCData data, Character character, NPCBehavior behavior, NPCNeeds needs, NPCPerception perception,
        NPCRelationship? playerRelationship = null, NPCMemory? memory = null, INPCWorldProvider? world = null)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Behavior = behavior ?? throw new ArgumentNullException(nameof(behavior));
        Needs = needs ?? throw new ArgumentNullException(nameof(needs));
        Perception = perception ?? throw new ArgumentNullException(nameof(perception));
        PlayerRelationship = playerRelationship ?? new NPCRelationship();
        Memory = memory ?? new NPCMemory();
        _world = world;
        ConfigureDefaultStateTransitions();
        StateMachine.Force(State);
    }

    public NPCScheduleEntry? GetScheduledActivity(int minuteOfDay, DayOfWeek day = DayOfWeek.Monday, string? weatherKey = null)
    {
        LastScheduledActivity = ScheduleManager.GetCurrent(Data.Schedule, minuteOfDay, day, weatherKey);
        return LastScheduledActivity;
    }

    public NPCDecision Evaluate(NPCDecisionContext context) => Behavior.Evaluate(this, context);

    public bool ApplyDecision(NPCDecision decision)
    {
        PendingArrivalState = null;
        if (Behavior.RequiresWorldDestination(decision.State) && !Behavior.IsDestinationAccessible(decision.DestinationId))
        {
            TrySetState(NPCState.Idle, false);
            return false;
        }
        if (!TrySetState(decision.State, false)) return false;
        PendingArrivalState = decision.ArrivalState;
        if (string.IsNullOrWhiteSpace(decision.DestinationId)) PendingArrivalState = null;
        DecisionApplied?.Invoke(decision);
        return true;
    }

    public void Tick(float deltaTime, float activity = 0f)
    {
        if (SimulationLevel == NPCSimulationLevel.Offline) return;
        if (SimulationLevel == NPCSimulationLevel.Full)
            Needs.Tick(deltaTime, activity);
        else if (SimulationLevel == NPCSimulationLevel.Partial)
            Needs.Tick(deltaTime * 0.5f, activity);
        else if (SimulationLevel == NPCSimulationLevel.Simplified)
            Needs.Tick(deltaTime * 0.1f, activity);

        SyncWorldMetadataFromCharacter();
        Perception.Expire(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(SimulationLevel == NPCSimulationLevel.Full ? 20 : 60));
    }

    public void SetSimulationLevel(NPCSimulationLevel level)
    {
        if (SimulationLevel == level) return;
        SimulationLevel = level;
        SimulationLevelChanged?.Invoke(level);
    }

    public bool SetState(NPCState state) => TrySetState(state, false);

    public void RestoreState(NPCState state) => TrySetState(state, true);

    private bool TrySetState(NPCState state, bool force)
    {
        if (State == state) return true;
        if (force) StateMachine.Force(state);
        else if (!StateMachine.TryTransition(state)) return false;
        State = state;
        Character.SetState(MapCharacterState(state));
        StateChanged?.Invoke(state);
        return true;
    }

    private void ConfigureDefaultStateTransitions()
    {
        StateMachine.Clear();
        var states = Enum.GetValues<NPCState>();
        foreach (var from in states)
        {
            if (from is NPCState.Dead or NPCState.Unavailable) continue;
            foreach (var to in states)
            {
                if (to is NPCState.Dead or NPCState.Unavailable || to == from) continue;
                StateMachine.Allow(from, to);
            }
            StateMachine.Allow(from, NPCState.Dead);
            StateMachine.Allow(from, NPCState.Unavailable);
        }
        // Dead and unavailable are terminal for normal AI transitions. Save loading may still use Force().
    }

    public void SyncWorldMetadataFromCharacter()
    {
        var p = Character.WorldPosition;
        if (string.IsNullOrWhiteSpace(p.RegionId) || string.IsNullOrWhiteSpace(p.LocationId)) return;
        string? buildingId = Data.World.BuildingId;
        if (_world is not null && _world.TryResolveCurrentAnchor(p.RegionId, p.LocationId, p.PointOfInterestId, null, out var anchor))
            buildingId = anchor.BuildingId;
        Data.World.RestoreRuntimeState(p.RegionId, p.LocationId, p.PointOfInterestId, buildingId, Character.Transform.X, Character.Transform.Y, Character.Transform.Z);
    }

    public void RestoreWorldState(string regionId, string locationId, string? pointOfInterestId, string? buildingId, double x, double y, double z)
    {
        Data.World.RestoreRuntimeState(regionId, locationId, pointOfInterestId, buildingId, x, y, z);
    }

    public void SyncWorldAnchor(NPCWorldAnchor anchor)
    {
        if (anchor is null) throw new ArgumentNullException(nameof(anchor));
        Data.World.RestoreRuntimeState(anchor.RegionId, anchor.LocationId ?? Data.World.LocationId, anchor.PointOfInterestId, anchor.BuildingId, Character.Transform.X, Character.Transform.Y, Character.Transform.Z);
        Character.SetWorldPosition(new CharacterPositionData(anchor.RegionId, anchor.LocationId ?? Data.World.LocationId, anchor.PointOfInterestId, Character.WorldPosition.Surface));
    }

    public void CompleteNavigation(string? destinationId)
    {
        if (!string.IsNullOrWhiteSpace(destinationId)) Data.World.UpdateRuntimeCoordinates(Character.Transform.X, Character.Transform.Y, Character.Transform.Z);
        if (PendingArrivalState is NPCState arrival)
        {
            PendingArrivalState = null;
            TrySetState(arrival, false);
        }
        else if (State == NPCState.Walking) TrySetState(NPCState.Idle, false);
    }

    public void ClearPendingArrival() => PendingArrivalState = null;

    public void CompleteNeedAction(NPCNeedAction action, float amount = 0.5f)
    {
        switch (action)
        {
            case NPCNeedAction.Eat: Needs.Eat(amount); break;
            case NPCNeedAction.Drink: Needs.Drink(amount); break;
            case NPCNeedAction.Sleep: Needs.Sleep(amount); break;
            case NPCNeedAction.Socialize: Needs.Socialize(amount); break;
            default: return;
        }
        NeedActionCompleted?.Invoke(action);
    }

    public void RestoreScheduleState(string? activity, string? destinationId)
    {
        RestoredScheduleActivity = string.IsNullOrWhiteSpace(activity) ? null : activity;
        RestoredScheduleDestinationId = string.IsNullOrWhiteSpace(destinationId) ? null : destinationId;
    }

    public enum NPCNeedAction { Eat, Drink, Sleep, Socialize }

    public void RestoreStory(string stateId, int knowledgeLevel, IReadOnlySet<string> secretFlags, NPCBackground? background = null) =>
        Data.Story.Restore(stateId, knowledgeLevel, secretFlags, background);

    public void Remember(NPCMemoryEvent memory)
    {
        Memory.Remember(memory);
        MemoryAdded?.Invoke(memory);
    }

    public bool ApplyDamage(float amount)
    {
        if (amount < 0f || float.IsNaN(amount) || float.IsInfinity(amount)) return false;
        var applied = Character.TryApplyHealthChange(-amount);
        if (Character.Stats.CurrentHealth <= 0f) RestoreState(NPCState.Dead);
        else if (Character.Stats.CurrentHealth <= Character.Stats.CriticalHealthThreshold) SetState(NPCState.Injured);
        return applied;
    }

    private static CharacterState MapCharacterState(NPCState state) => state switch
    {
        NPCState.Walking => CharacterState.Walking,
        NPCState.Running or NPCState.Fleeing => CharacterState.Running,
        NPCState.Injured => CharacterState.Injured,
        NPCState.Dead => CharacterState.Dead,
        _ => CharacterState.Idle
    };
}
