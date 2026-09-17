using System;
using Game.NPC.Core;
using Game.NPC.Data;
using Game.NPC.Interfaces;
namespace Game.NPC.AI;
public sealed class NPCAISimulator
{
    private readonly INPCTimeProvider _time;
    private readonly INPCWeatherProvider? _weather;
    public NPCAISimulator(INPCTimeProvider time,INPCWeatherProvider? weather=null){_time=time??throw new ArgumentNullException(nameof(time));_weather=weather;}
    public NPCDecision Tick(NPCController npc,string? foodDestinationId=null,string? drinkDestinationId=null,string? restDestinationId=null,string? socialDestinationId=null,string? safeDestinationId=null,string? questDestinationId=null)
    {
        if(npc is null)throw new ArgumentNullException(nameof(npc));
        var scheduled=npc.GetScheduledActivity(_time.MinuteOfDay,_time.DayOfWeek,_weather?.CurrentWeatherKey);
        var threat=npc.Perception.HasThreat(out var stimulus);
        var cautious=npc.Data.Personality.Traits.Contains(PersonalityTrait.Cautious);
        var aggressive=npc.Data.Personality.Traits.Contains(PersonalityTrait.Aggressive)||npc.Data.Personality.Aggression>=.75f;
        var investigate=threat&&stimulus is not null&&!stimulus.IsHostile&&!cautious;
        var combat=threat&&stimulus is not null&&stimulus.IsHostile&&aggressive;
        var flee=threat&&(!aggressive||cautious||npc.Needs.FeelsUnsafe);
        var context=new NPCDecisionContext(ThreatDetected:threat,ThreatSourceId:stimulus?.SourceId,SafeDestinationId:safeDestinationId,WeatherUnsafe:_weather?.IsUnsafeForNPCs??false,QuestRelevant:!string.IsNullOrWhiteSpace(questDestinationId),QuestDestinationId:questDestinationId,ScheduleActive:scheduled is not null,ScheduleCanInterrupt:scheduled?.CanInterrupt ?? true,ScheduleActivity:scheduled?.Activity,ScheduleDestinationId:scheduled?.DestinationId,NeedsFood:npc.Needs.NeedsFood,FoodDestinationId:foodDestinationId,NeedsDrink:npc.Needs.NeedsDrink,DrinkDestinationId:drinkDestinationId,NeedsRest:npc.Needs.NeedsRest,RestDestinationId:restDestinationId,NeedsSocial:npc.Needs.NeedsSocial,SocialDestinationId:socialDestinationId,ShouldFlee:flee,ShouldInvestigate:investigate,ShouldCombat:combat);
        var decision=npc.Evaluate(context);npc.ApplyDecision(decision);return decision;
    }
}
