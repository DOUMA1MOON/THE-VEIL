using System;
using System.Collections.Generic;
using Game.NPC.AI;
using Game.NPC.Core;
using Game.Combat.Interfaces;

namespace Game.Combat.Core;

public enum CombatSimulationMode { Full, Partial, Simplified, Disabled }

/// <summary>Uses NPCController.SimulationLevel as the sole authority. Scheduler only owns timing policy.</summary>
public sealed class CombatSimulationScheduler : ICombatSimulationPolicy
{
    private readonly Dictionary<string, long> _nextProcess = new();
    public float FullIntervalSeconds { get; set; } = 0.05f;
    public float PartialIntervalSeconds { get; set; } = 0.15f;
    public float SimplifiedIntervalSeconds { get; set; } = 0.5f;
    public NPCSimulationLevel GetLevel(NPCController npc) => npc?.SimulationLevel ?? throw new ArgumentNullException(nameof(npc));
    public CombatSimulationMode GetMode(NPCController npc) => GetLevel(npc) switch
    {
        NPCSimulationLevel.Full => CombatSimulationMode.Full,
        NPCSimulationLevel.Partial => CombatSimulationMode.Partial,
        NPCSimulationLevel.Simplified => CombatSimulationMode.Simplified,
        _ => CombatSimulationMode.Disabled
    };
    public bool ShouldProcess(NPCController npc, long timestamp)
    {
        if (npc is null) throw new ArgumentNullException(nameof(npc));
        timestamp = CombatClock.ResolveTimestamp(timestamp);
        var mode = GetMode(npc); if (mode == CombatSimulationMode.Disabled) return false;
        if (!_nextProcess.TryGetValue(npc.Data.Identity.NpcId, out var next) || timestamp >= next)
        { _nextProcess[npc.Data.Identity.NpcId] = CombatClock.SaturatingAdd(timestamp, IntervalMilliseconds(mode)); return true; }
        return false;
    }
    public bool IsFull(NPCController npc) => GetMode(npc) == CombatSimulationMode.Full;
    public bool IsPartial(NPCController npc) => GetMode(npc) == CombatSimulationMode.Partial;
    public bool IsSimplified(NPCController npc) => GetMode(npc) == CombatSimulationMode.Simplified;
    public bool IsFullMode(NPCController npc) => IsFull(npc);
    public bool IsPartialMode(NPCController npc) => IsPartial(npc);
    public bool IsSimplifiedMode(NPCController npc) => IsSimplified(npc);
    /// <summary>Pure mode predicates. These methods never consume a scheduler slot.</summary>
    public bool ShouldRunFull(NPCController npc) => GetMode(npc) == CombatSimulationMode.Full;
    public bool ShouldRunPartial(NPCController npc) => GetMode(npc) == CombatSimulationMode.Partial;
    public bool ShouldRunSimplified(NPCController npc) => GetMode(npc) == CombatSimulationMode.Simplified;
    /// <summary>Consumes a timing slot only when the requested mode is active and due.</summary>
    public bool TryAcquireFull(NPCController npc, long timestamp = 0) => ShouldRunFull(npc) && ShouldProcess(npc, timestamp);
    public bool TryAcquirePartial(NPCController npc, long timestamp = 0) => ShouldRunPartial(npc) && ShouldProcess(npc, timestamp);
    public bool TryAcquireSimplified(NPCController npc, long timestamp = 0) => ShouldRunSimplified(npc) && ShouldProcess(npc, timestamp);
    public void Process(NPCController npc, long timestamp, Action full, Action partial, Action simplified)
    {
        if (full is null) throw new ArgumentNullException(nameof(full));
        if (partial is null) throw new ArgumentNullException(nameof(partial));
        if (simplified is null) throw new ArgumentNullException(nameof(simplified));
        if (!ShouldProcess(npc, timestamp)) return;
        switch (GetMode(npc)) { case CombatSimulationMode.Full: full(); break; case CombatSimulationMode.Partial: partial(); break; case CombatSimulationMode.Simplified: simplified(); break; }
    }
    public void Process(NPCController npc, Action full, Action simplified) => Process(npc, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), full, simplified, simplified);
    public void Remove(string entityId) { if (!string.IsNullOrWhiteSpace(entityId)) _nextProcess.Remove(entityId); }
    public void Remove(NPCController npc) { if (npc is not null) Remove(npc.Data.Identity.NpcId); }
    private long IntervalMilliseconds(CombatSimulationMode mode) => Math.Max(1L, (long)(MathF.Max(0.001f, mode switch { CombatSimulationMode.Full => FullIntervalSeconds, CombatSimulationMode.Partial => PartialIntervalSeconds, _ => SimplifiedIntervalSeconds }) * 1000f));
}
