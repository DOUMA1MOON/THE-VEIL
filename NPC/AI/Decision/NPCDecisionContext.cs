using Game.NPC.Core;
using Game.NPC.Schedule;

namespace Game.NPC.AI;

public sealed record NPCDecisionContext(
    bool PlayerNearby = false,
    bool ThreatDetected = false,
    string? ThreatSourceId = null,
    string? SafeDestinationId = null,
    bool WeatherUnsafe = false,
    bool LocationRestricted = false,
    bool QuestRelevant = false,
    string? QuestDestinationId = null,
    bool ScheduleActive = false,
    bool ScheduleCanInterrupt = true,
    NPCScheduleActivity? ScheduleActivity = null,
    string? ScheduleDestinationId = null,
    bool NeedsFood = false,
    string? FoodDestinationId = null,
    bool NeedsDrink = false,
    string? DrinkDestinationId = null,
    bool NeedsRest = false,
    string? RestDestinationId = null,
    bool NeedsSocial = false,
    string? SocialDestinationId = null,
    bool ShouldFlee = false,
    bool ShouldInvestigate = false,
    bool ShouldCombat = false);

public sealed record NPCDecision(NPCState State, string? DestinationId = null, string? Reason = null, NPCState? ArrivalState = null);
