using System.Collections.Generic;

namespace Game.World.Expansion
{
    public sealed record WorldRegionDefinition(
        string RegionId,
        string DisplayNameKey,
        string BiomeId,
        IReadOnlyList<string> ConnectedRegionIds,
        IReadOnlyList<string> PointOfInterestIds);

    public sealed record WorldExpansionDefinition(
        IReadOnlyList<WorldRegionDefinition> Regions,
        float RecommendedWorldScaleKm = 64f,
        bool SeamlessStreaming = true);
}
