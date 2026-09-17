namespace Game.NPC.Interfaces;
public interface INPCFactionProvider
{
    string? GetFactionId(string npcId);
    float GetFactionRelation(string npcId,string otherFactionId);
    bool IsAllowedInArea(string npcId,string areaId);
}
