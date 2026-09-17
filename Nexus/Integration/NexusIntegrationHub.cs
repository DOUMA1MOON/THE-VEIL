namespace Game.Nexus.Integration;
using Game.Nexus.Core;
public sealed class NexusIntegrationHub
{
    public NexusIntegrationHub(Nexus nexus){Nexus=nexus??throw new ArgumentNullException(nameof(nexus));}
    public Nexus Nexus { get; }
}
