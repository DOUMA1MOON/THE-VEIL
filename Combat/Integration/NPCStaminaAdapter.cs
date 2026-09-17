using System;
using Game.Combat.Interfaces;
using Game.NPC.Core;

namespace Game.Combat.Integration;

/// <summary>Adapter over the NPC's existing Character stamina; no second stamina state is stored.</summary>
public sealed class NPCStaminaAdapter : ICombatStaminaProvider, ICombatStaminaRefundProvider
{
    private readonly NPCController _npc;
    public NPCStaminaAdapter(NPCController npc) => _npc = npc ?? throw new ArgumentNullException(nameof(npc));
    public bool TrySpend(string entityId, float amount) => entityId == _npc.Data.Identity.NpcId && _npc.Character.TrySpendStamina(amount);
    public void Refund(string entityId, float amount) { if (entityId == _npc.Data.Identity.NpcId && amount > 0f) _npc.Character.RestoreStamina(amount); }
}
