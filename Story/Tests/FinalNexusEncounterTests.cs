using Game.Story.Core;
using Game.Story.FinalEncounter;

namespace Game.Story.Tests;

public static class FinalNexusEncounterTests
{
    public static void Run()
    {
        var e = new FinalNexusEncounterController(5);

        for (var i = 0; i < 4; i++)
            e.RegisterPlayerDefeat();

        if (e.ToaAppeared) throw new Exception("TOA appeared too early.");

        e.RegisterPlayerDefeat();

        if (!e.ToaAppeared) throw new Exception("TOA did not appear at threshold.");
        if (!e.Flags.Contains(StoryFlags.NexusDidNotFightAtFullPower))
            throw new Exception("Nexus restraint flag missing.");

        e.RepositionNexusBehindToa();
        e.RevealTruth();
        e.Complete();

        if (e.Phase != FinalEncounterPhase.Complete)
            throw new Exception("Final encounter did not complete.");
    }
}
