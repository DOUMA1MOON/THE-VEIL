using System.Collections.Generic;
using Game.NPC.Core;

namespace Game.NPC.Interfaces;

public static class NPCLocalizationKeys
{
    private static readonly IReadOnlyDictionary<NPCState,string> StateKeys = new Dictionary<NPCState,string>
    {
        [NPCState.Idle] = "npc.state.idle", [NPCState.Walking] = "npc.state.walking", [NPCState.Working] = "npc.state.working",
        [NPCState.Talking] = "npc.state.talking", [NPCState.Eating] = "npc.state.eating", [NPCState.Sleeping] = "npc.state.sleeping",
        [NPCState.Resting] = "npc.state.resting", [NPCState.Running] = "npc.state.running", [NPCState.Fleeing] = "npc.state.fleeing",
        [NPCState.Investigating] = "npc.state.investigating", [NPCState.Searching] = "npc.state.searching", [NPCState.Following] = "npc.state.following",
        [NPCState.Combat] = "npc.state.combat", [NPCState.Injured] = "npc.state.injured", [NPCState.Suspicious] = "npc.state.suspicious",
        [NPCState.Alert] = "npc.state.alert", [NPCState.QuestRelated] = "npc.state.quest_related", [NPCState.Dead] = "npc.state.dead",
        [NPCState.Unavailable] = "npc.state.unavailable"
    };
    public static string GetStateKey(NPCState state) => StateKeys.TryGetValue(state, out var key) ? key : "npc.state.unknown";
}
