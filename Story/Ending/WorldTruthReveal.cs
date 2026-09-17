namespace Game.Story.Ending;

using Game.Story.Core;

public sealed record WorldTruthReveal(
    bool VillageWasDamagedByHumanConflict,
    bool ToaArrivedAfterTheInitialDisaster,
    bool ToaUsedSecrecyForAHiddenPurpose,
    bool NexusWasRestrained,
    IReadOnlyList<string> UnlockedUnderstandingFlags);

public static class WorldTruthRevealFactory
{
    public static WorldTruthReveal Create()
    {
        return new WorldTruthReveal(
            VillageWasDamagedByHumanConflict: true,
            ToaArrivedAfterTheInitialDisaster: true,
            ToaUsedSecrecyForAHiddenPurpose: true,
            NexusWasRestrained: true,
            UnlockedUnderstandingFlags: new[]
            {
                StoryFlags.VillageConflictPredatesToa,
                StoryFlags.NexusDidNotFightAtFullPower,
                StoryFlags.WorldTruthRevealed,
                StoryFlags.HumanityIsNotInnocent,
                StoryFlags.EndingTruthUnderstood
            });
    }
}
