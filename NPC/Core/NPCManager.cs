using System;
using System.Collections.Generic;
using Game.NPC.Data;
using Game.NPC.AI;

namespace Game.NPC.Core;

public sealed class NPCManager
{
    private readonly Dictionary<string, NPCController> _active = new(StringComparer.Ordinal);
    private readonly HashSet<string> _offlineRegions = new(StringComparer.Ordinal);
    public int ActiveCount => _active.Count;
    public IEnumerable<NPCController> ActiveNPCs => _active.Values;

    public bool Register(NPCController npc)
    {
        if (npc is null) throw new ArgumentNullException(nameof(npc));
        var id = npc.Data.Identity.NpcId;
        return _active.TryAdd(id, npc);
    }
    public bool Unregister(string npcId) => _active.Remove(RequireId(npcId));
    public bool TryGet(string npcId, out NPCController npc) => _active.TryGetValue(RequireId(npcId), out npc!);

    public void UpdateSimulation(float playerX, float playerY, float playerZ)
    {
        foreach (var npc in _active.Values)
        {
            var t = npc.Character.Transform;
            var dx = t.X - playerX; var dy = t.Y - playerY; var dz = t.Z - playerZ;
            var distance = MathF.Sqrt(dx * dx + dy * dy + dz * dz);
            npc.SetSimulationLevel(_offlineRegions.Contains(npc.Data.World.RegionId)
                ? NPCSimulationLevel.Offline
                : NPCSimulationPolicy.GetLevel(distance));
        }
    }

    public void SetRegionStreamingState(string regionId, bool loaded)
    {
        if (string.IsNullOrWhiteSpace(regionId)) throw new ArgumentException("Region ID cannot be empty.", nameof(regionId));
        if (loaded) _offlineRegions.Remove(regionId);
        else _offlineRegions.Add(regionId);
    }

    private static string RequireId(string value) => string.IsNullOrWhiteSpace(value)
        ? throw new ArgumentException("NPC ID cannot be empty.", nameof(value)) : value;
}
