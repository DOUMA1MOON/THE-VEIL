namespace Game.Combat.Interfaces;

public interface ICombatFactionProvider
{
    string? GetFactionId(string entityId);
    float GetRelation(string entityId, string otherFactionId);
    bool IsFriendly(string sourceId, string targetId);
    bool IsHostile(string sourceId, string targetId);
}
