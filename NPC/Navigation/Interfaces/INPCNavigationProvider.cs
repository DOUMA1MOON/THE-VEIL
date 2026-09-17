using System;
using System.Collections.Generic;
using Game.Characters.Core;

namespace Game.NPC.Interfaces;

public interface INPCNavigationProvider
{
    bool CanReach(string destinationId);
    bool TryGetRoute(string destinationId, out NPCRoute route);
}

public sealed record NPCRoute
{
    public string DestinationId { get; init; }
    public IReadOnlyList<CharacterTransformData> Waypoints { get; init; }

    public NPCRoute(string destinationId, IReadOnlyList<CharacterTransformData> waypoints)
    {
        if (string.IsNullOrWhiteSpace(destinationId)) throw new ArgumentException("Destination ID is required.", nameof(destinationId));
        if (waypoints is null) throw new ArgumentNullException(nameof(waypoints));
        DestinationId = destinationId; Waypoints = waypoints;
    }

    public void Deconstruct(out string destinationId, out IReadOnlyList<CharacterTransformData> waypoints)
    {
        destinationId = DestinationId; waypoints = Waypoints;
    }
}
