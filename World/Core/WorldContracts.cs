using Game.World.Locations;
using Game.World.PointsOfInterest;
using Game.World.Regions;

namespace Game.World.Core;

public interface IWorldReadService
{
    bool TryGetRegion(WorldId regionId, out WorldRegion region);
    bool TryGetLocation(WorldId locationId, out WorldLocation location);
    bool TryGetPointOfInterest(WorldId poiId, out WorldPointOfInterest pointOfInterest);
}

public interface IWorldStreamingService
{
    ValueTask LoadRegionAsync(WorldId regionId, CancellationToken cancellationToken = default);
    ValueTask UnloadRegionAsync(WorldId regionId, CancellationToken cancellationToken = default);
    bool IsRegionLoaded(WorldId regionId);
}

public interface IWorldStateProvider
{
    bool TryGetState(WorldId objectId, out WorldObjectState state);
}

public interface IWorldEventSink
{
    void Publish(WorldEvent worldEvent);
}

public abstract record WorldEvent(WorldId SourceId);

public sealed record WorldObjectStateChangedEvent(WorldId SourceId, WorldObjectState PreviousState, WorldObjectState CurrentState) : WorldEvent(SourceId);
public sealed record WorldRegionLoadedEvent(WorldId SourceId) : WorldEvent(SourceId);
public sealed record WorldRegionUnloadedEvent(WorldId SourceId) : WorldEvent(SourceId);
