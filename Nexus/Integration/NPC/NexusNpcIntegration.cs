namespace Game.Nexus.Integration.NPC;
using Game.Nexus.Interfaces;
using Game.NPC.Core;
public sealed class NexusNpcIntegration:INexusNpcContext
{
    private readonly NPCManager _manager;
    public NexusNpcIntegration(NPCManager manager)=>_manager=manager??throw new ArgumentNullException(nameof(manager));
    public IReadOnlyList<string> ActiveNpcIds=>_manager.ActiveNPCs.Select(x=>x.Data.Identity.NpcId).ToList();
    public bool Exists(string id)=>_manager.TryGet(id,out _);
    public bool IsAlive(string id)=>_manager.TryGet(id,out var npc)&&npc.State!=NPCState.Dead;
    public bool TrySetState(string id,NPCState state)=>_manager.TryGet(id,out var npc)&&npc.SetState(state);
}
