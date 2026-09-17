namespace Game.Nexus.Data
{
    /// <summary>
    /// Canonical visual asset contract for Nexus.
    /// Runtime rendering is resolved by the game engine adapter.
    /// </summary>
    public sealed record NexusVisualProfile(
        string ProfileId = "character.visual.nexus.canonical",
        string HeadAssetId = "asset.character.nexus.head.closed.canonical",
        string ArmorAssetId = "asset.character.nexus.armor.canonical",
        string MaterialSetId = "material.character.nexus.graphite.dark",
        string SkeletonAssetId = "skeleton.character.nexus.humanoid.canonical",
        string DefaultAnimationSetId = "animation.character.nexus.base"
    );
}
