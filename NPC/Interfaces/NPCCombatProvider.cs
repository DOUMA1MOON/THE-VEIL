namespace Game.NPC.Interfaces;

public interface INPCCombatProvider
{
    bool CanAttack(string npcId, string targetId);
    bool CanReceiveDamage(string npcId);
    void OnCombatStateChanged(string npcId, bool inCombat);
}
