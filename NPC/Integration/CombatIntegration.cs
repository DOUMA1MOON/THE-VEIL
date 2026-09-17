using System;
using Game.NPC.Interfaces;
namespace Game.NPC.Integration;
public sealed class CombatIntegration
{
    private readonly INPCCombatProvider _provider;
    public CombatIntegration(INPCCombatProvider provider)=>_provider=provider??throw new ArgumentNullException(nameof(provider));
    public bool CanAttack(string npcId,string targetId)=>_provider.CanAttack(npcId,targetId);
    public bool CanReceiveDamage(string npcId)=>_provider.CanReceiveDamage(npcId);
}
