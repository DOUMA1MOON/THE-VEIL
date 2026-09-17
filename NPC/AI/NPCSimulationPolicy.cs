namespace Game.NPC.AI;

public static class NPCSimulationPolicy
{
    public static NPCSimulationLevel GetLevel(float distance)
    {
        if (distance < 30f) return NPCSimulationLevel.Full;
        if (distance < 120f) return NPCSimulationLevel.Partial;
        if (distance < 500f) return NPCSimulationLevel.Simplified;
        return NPCSimulationLevel.Offline;
    }
}
