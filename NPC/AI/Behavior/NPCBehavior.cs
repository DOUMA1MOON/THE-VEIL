using System;
using Game.NPC.Core;
using Game.NPC.Interfaces;
using Game.NPC.Data;
using Game.NPC.Schedule;

namespace Game.NPC.AI;

public sealed class NPCBehavior
{
    private readonly INPCWorldProvider _world;
    public NPCBehavior(INPCWorldProvider world) => _world = world ?? throw new ArgumentNullException(nameof(world));

    public NPCDecision Evaluate(NPCController npc, NPCDecisionContext context)
    {
        if (!npc.Character.IsAvailable) return new(NPCState.Unavailable, null, NPCDecisionReasons.Unavailable);
        if (npc.Character.Stats.CurrentHealth <= 0f) return new(NPCState.Dead, null, NPCDecisionReasons.Dead);
        if (context.LocationRestricted) return new(NPCState.Fleeing, context.SafeDestinationId, NPCDecisionReasons.Restricted);
        if (context.ShouldFlee || (context.ThreatDetected && npc.Data.Personality.Traits.Contains(PersonalityTrait.Cowardly)))
            return new(NPCState.Fleeing, context.SafeDestinationId, NPCDecisionReasons.Threat);
        if (context.ShouldCombat) return new(NPCState.Combat, context.ThreatSourceId, NPCDecisionReasons.Combat);
        if (context.ShouldInvestigate) return new(NPCState.Investigating, context.ThreatSourceId, NPCDecisionReasons.Investigate);
        if (context.WeatherUnsafe) return string.IsNullOrWhiteSpace(context.SafeDestinationId)
            ? new(NPCState.Resting, null, NPCDecisionReasons.Weather)
            : new(NPCState.Walking, context.SafeDestinationId, NPCDecisionReasons.Weather, NPCState.Resting);
        var routineNeedsAllowed = !context.ScheduleActive || context.ScheduleCanInterrupt;
        if (routineNeedsAllowed && context.NeedsDrink) return new(NPCState.Walking, context.DrinkDestinationId, NPCDecisionReasons.Thirst);
        if (routineNeedsAllowed && context.NeedsFood) return new(NPCState.Walking, context.FoodDestinationId, NPCDecisionReasons.Hunger);
        if (routineNeedsAllowed && context.NeedsRest) return string.IsNullOrWhiteSpace(context.RestDestinationId)
            ? new(NPCState.Resting, null, NPCDecisionReasons.Fatigue)
            : new(NPCState.Walking, context.RestDestinationId, NPCDecisionReasons.Fatigue, NPCState.Resting);
        if (routineNeedsAllowed && context.NeedsSocial) return new(NPCState.Walking, context.SocialDestinationId, NPCDecisionReasons.Social);
        if (context.QuestRelevant) return string.IsNullOrWhiteSpace(context.QuestDestinationId)
            ? new(NPCState.QuestRelated, null, NPCDecisionReasons.Quest)
            : new(NPCState.Walking, context.QuestDestinationId, NPCDecisionReasons.Quest, NPCState.QuestRelated);
        if (context.ScheduleActive)
        {
            var state = context.ScheduleActivity switch
            {
                NPCScheduleActivity.Sleep => NPCState.Sleeping,
                NPCScheduleActivity.Eat => NPCState.Eating,
                NPCScheduleActivity.Work => NPCState.Working,
                NPCScheduleActivity.Rest => NPCState.Resting,
                NPCScheduleActivity.Socialize => NPCState.Talking,
                NPCScheduleActivity.Quest => NPCState.QuestRelated,
                NPCScheduleActivity.Patrol or NPCScheduleActivity.Travel => NPCState.Walking,
                _ => NPCState.Idle
            };
            if (!string.IsNullOrWhiteSpace(context.ScheduleDestinationId) && RequiresWorldDestination(state) && state != NPCState.Walking)
                return new(NPCState.Walking, context.ScheduleDestinationId, NPCDecisionReasons.Schedule, state);
            return new(state, context.ScheduleDestinationId, NPCDecisionReasons.Schedule);
        }
        return new NPCDecision(NPCState.Idle, null, null, null);
    }

    public bool IsDestinationAccessible(string? destinationId) =>
        string.IsNullOrWhiteSpace(destinationId) || _world.IsAccessible(destinationId);

    public bool RequiresWorldDestination(NPCState state) => state is
        NPCState.Walking or NPCState.Running or NPCState.Fleeing or NPCState.Resting or
        NPCState.QuestRelated or NPCState.Working or NPCState.Sleeping or NPCState.Eating or NPCState.Talking;
}
