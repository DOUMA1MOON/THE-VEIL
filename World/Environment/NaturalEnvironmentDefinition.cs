using System.Collections.Generic;

namespace Game.World.Environment
{
    public sealed record NaturalEnvironmentDefinition(
        string RegionId,
        IReadOnlyList<string> GroundCover,
        IReadOnlyList<string> FlowerSpecies,
        IReadOnlyList<string> TreeSpecies,
        IReadOnlyList<string> RockTypes,
        string WaterProfileId,
        string SkyProfileId,
        string LightingProfileId);
}
