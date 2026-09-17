using System;

namespace Game.NPC.Spawn;

public sealed class NPCSpawnPolicy
{
    public bool CanSpawn(NPCSpawnRequest request)
    {
        if (request is null) return false;
        request.Validate();
        if (request.PopulationBudget <= 0 || request.AvailableSpawnSlots <= 0) return false;
        if (request.ExistingNpcCount >= request.PopulationBudget) return false;
        if (!request.LocationAccessible) return false;
        if (request.IsUniqueStoryNpc && request.UniqueNpcAlreadyActive) return false;
        return true;
    }

    public int GetSuggestedCount(NPCSpawnRequest request)
    {
        if (!CanSpawn(request)) return 0;
        var remainingBudget = Math.Max(0, request.PopulationBudget - request.ExistingNpcCount);
        var count = Math.Min(remainingBudget, request.AvailableSpawnSlots);
        if (request.IsNight) count = Math.Max(0, count / 3);
        if (request.WeatherUnsafe) count = Math.Max(0, count / 2);
        if (request.IsUniqueStoryNpc) count = Math.Min(count, 1);
        return count;
    }
}
