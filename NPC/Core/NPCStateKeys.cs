using System;
using System.Collections.Generic;

namespace Game.NPC.Core;

public static class NPCStateKeys
{
    private static readonly IReadOnlyDictionary<NPCState,string> Keys = new Dictionary<NPCState,string>
    {
        [NPCState.Idle]="idle", [NPCState.Walking]="walking", [NPCState.Working]="working", [NPCState.Talking]="talking",
        [NPCState.Eating]="eating", [NPCState.Sleeping]="sleeping", [NPCState.Resting]="resting", [NPCState.Running]="running",
        [NPCState.Fleeing]="fleeing", [NPCState.Investigating]="investigating", [NPCState.Searching]="searching", [NPCState.Following]="following",
        [NPCState.Combat]="combat", [NPCState.Injured]="injured", [NPCState.Suspicious]="suspicious", [NPCState.Alert]="alert",
        [NPCState.QuestRelated]="quest_related", [NPCState.Dead]="dead", [NPCState.Unavailable]="unavailable"
    };
    public static string ToKey(NPCState state) => Keys.TryGetValue(state,out var key) ? key : "unknown";
    public static bool TryParse(string? key,out NPCState state)
    {
        foreach(var pair in Keys) if(string.Equals(pair.Value,key,StringComparison.OrdinalIgnoreCase)){state=pair.Key;return true;}
        state=NPCState.Idle;return false;
    }
}
