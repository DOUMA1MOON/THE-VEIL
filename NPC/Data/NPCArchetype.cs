using System;
using System.Collections.Generic;
namespace Game.NPC.Data;
public enum NPCArchetype{Villager,Farmer,Merchant,Doctor,Mechanic,Guard,Soldier,FormerSoldier,Worker,Engineer,Scientist,Researcher,Driver,Pilot,Fisher,Hunter,Official,Entrepreneur,Criminal,Mercenary,GroupLeader,ToaCorporationMember,Passerby,Child,Teenager,StoryUnique}
public enum PersonalityTrait{Calm,Aggressive,Cautious,Friendly,Suspicious,Greedy,Honest,Dishonest,Cowardly,Brave,Curious,Reserved,Sociable,Authoritative,Dependent,Independent}
public sealed class NPCPersonality
{
 public IReadOnlySet<PersonalityTrait> Traits{get;} public float Aggression{get;} public float Curiosity{get;} public float Sociability{get;} public float Caution{get;}
 public NPCPersonality(IReadOnlySet<PersonalityTrait> traits,float aggression=.5f,float curiosity=.5f,float sociability=.5f,float caution=.5f){Traits=traits??throw new ArgumentNullException(nameof(traits));Aggression=Clamp01(aggression);Curiosity=Clamp01(curiosity);Sociability=Clamp01(sociability);Caution=Clamp01(caution);}
 private static float Clamp01(float value)=>float.IsNaN(value)||float.IsInfinity(value)?throw new ArgumentOutOfRangeException(nameof(value)):Math.Clamp(value,0f,1f);
}
