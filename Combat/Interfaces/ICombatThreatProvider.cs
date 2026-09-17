namespace Game.Combat.Interfaces;

public interface ICombatThreatProvider
{
    float GetThreat(string sourceId, string targetId, long timestamp = 0);
    void AddThreat(string sourceId, string targetId, float amount);
    void AddThreat(string sourceId, string targetId, float amount, long timestamp) => AddThreat(sourceId, targetId, amount);
    void Remove(string sourceId, string targetId);
}
