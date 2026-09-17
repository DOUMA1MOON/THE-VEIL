namespace Game.Nexus.Core;
public sealed class NexusStateData
{
    public NexusState State { get; set; } = NexusState.Uninitialized;
    public NexusMode Mode { get; set; } = NexusMode.Normal;
    public NexusRelationToPlayer PlayerRelation { get; set; } = NexusRelationToPlayer.Unknown;
    public NexusAccessLevel AccessLevel { get; set; } = NexusAccessLevel.Public;
    public bool Initialized { get; set; }
    public long Revision { get; set; }
}
