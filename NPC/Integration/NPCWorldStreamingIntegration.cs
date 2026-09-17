using System;
using Game.World.Core;
using Game.NPC.AI;
using Game.NPC.Core;

namespace Game.NPC.Integration;

/// <summary>Adapter for the existing World streaming lifecycle. The World module remains the owner of loading.
/// The host forwards WorldRegionLoadedEvent/WorldRegionUnloadedEvent here; NPC only activates/deactivates its own instances.</summary>
public sealed class NPCWorldStreamingIntegration
{
    private readonly NPCManager _manager;
    public NPCWorldStreamingIntegration(NPCManager manager) => _manager = manager ?? throw new ArgumentNullException(nameof(manager));

    public void OnRegionLoaded(WorldRegionLoadedEvent evt)
    {
        if (evt is null) throw new ArgumentNullException(nameof(evt));
        _manager.SetRegionStreamingState(evt.SourceId.Value, true);
        foreach (var npc in _manager.ActiveNPCs)
            if (npc.Data.World.RegionId == evt.SourceId.Value) npc.SetSimulationLevel(NPCSimulationLevel.Full);
    }

    public void OnRegionUnloaded(WorldRegionUnloadedEvent evt)
    {
        if (evt is null) throw new ArgumentNullException(nameof(evt));
        _manager.SetRegionStreamingState(evt.SourceId.Value, false);
        foreach (var npc in _manager.ActiveNPCs)
            if (npc.Data.World.RegionId == evt.SourceId.Value) npc.SetSimulationLevel(NPCSimulationLevel.Offline);
    }
}
