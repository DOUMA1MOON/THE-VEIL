using Game.NPC.Core; using Game.Inventory.Interfaces;
namespace Game.Inventory.Integration;
public sealed class NPCIntegration
{
    private readonly NPCController _npc; public IInventory Inventory {get;}
    public NPCIntegration(NPCController npc,IInventory inventory){_npc=npc??throw new ArgumentNullException(nameof(npc));Inventory=inventory??throw new ArgumentNullException(nameof(inventory));}
    public string NpcId=>_npc.Data.Identity.NpcId;
}
