namespace Game.Nexus.Data;
using Game.Nexus.Core;
public sealed record NexusConfiguration(
    string Id="nexus",
    string ToaId="toa",
    NexusAccessLevel InitialAccessLevel=NexusAccessLevel.ToaLevel,
    bool RevealIdentityAtStart=false);
