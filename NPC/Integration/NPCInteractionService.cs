using System;
using Game.NPC.Core;
using Game.NPC.Interfaces;

namespace Game.NPC.Integration;

public sealed class NPCInteractionService : INPCInteraction, INPCUIStateProvider
{
    private readonly NPCManager _manager;
    private readonly Func<string, bool>? _questAvailability;
    public NPCInteractionService(NPCManager manager, Func<string, bool>? questAvailability = null)
    {
        _manager=manager??throw new ArgumentNullException(nameof(manager));
        _questAvailability=questAvailability;
    }
    public bool CanInteract(string npcId,string playerId)=>_manager.TryGet(npcId,out var npc)&&npc.Character.IsAvailable&&npc.State!=NPCState.Dead;
    public NPCInteractionState GetInteractionState(string npcId,string playerId){if(!_manager.TryGet(npcId,out var npc))return NPCInteractionState.Unavailable;return npc.State switch{NPCState.Dead=>NPCInteractionState.Dead,NPCState.Combat=>NPCInteractionState.Hostile,NPCState.Injured=>NPCInteractionState.Injured,_=>CanInteract(npcId,playerId)?NPCInteractionState.Available:NPCInteractionState.Unavailable};}
    public NPCUIState GetState(string npcId){if(!_manager.TryGet(npcId,out var n))throw new ArgumentException("Unknown NPC.",nameof(npcId));return new(npcId,n.Data.Identity.CharacterNameLocalizationKey,n.Data.Identity.ProfessionLocalizationKey,CanInteract(npcId,string.Empty),NPCLocalizationKeys.GetStateKey(n.State),n.PlayerRelationship.OverallScore,_questAvailability?.Invoke(npcId) ?? false);}
}
