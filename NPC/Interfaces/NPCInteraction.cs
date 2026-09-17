namespace Game.NPC.Interfaces;

public interface INPCInteraction
{
    bool CanInteract(string npcId, string playerId);
    NPCInteractionState GetInteractionState(string npcId, string playerId);
}

public enum NPCInteractionState { Unavailable, Available, Talking, Hostile, Injured, Dead }
