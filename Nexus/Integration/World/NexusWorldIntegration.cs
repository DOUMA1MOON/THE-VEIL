namespace Game.Nexus.Integration.World;
using Game.Nexus.Interfaces;
using Game.World.Core;
public sealed class NexusWorldIntegration:INexusWorldContext
{
    private readonly IWorldReadService _world;
    public NexusWorldIntegration(IWorldReadService world)=>_world=world??throw new ArgumentNullException(nameof(world));
    public bool IsAvailable(string id){try{var w=WorldId.Create(id);if(_world.TryGetRegion(w,out var r))return r.Availability==TerritoryAvailability.Available;if(_world.TryGetLocation(w,out var l))return l.Availability==TerritoryAvailability.Available;if(_world.TryGetPointOfInterest(w,out var p))return p.Availability==TerritoryAvailability.Available;}catch(ArgumentException){}return false;}
    public bool IsRestricted(string id){try{var w=WorldId.Create(id);if(_world.TryGetRegion(w,out var r))return r.Availability==TerritoryAvailability.Restricted;if(_world.TryGetLocation(w,out var l))return l.Availability==TerritoryAvailability.Restricted;if(_world.TryGetPointOfInterest(w,out var p))return p.Availability==TerritoryAvailability.Restricted;}catch(ArgumentException){}return false;}
    public bool IsDangerous(string id)=>false; // World module exposes availability/state, not a danger semantic; Nexus must not invent one.
    public bool TryGetPosition(string id,out WorldCoordinate position){position=WorldCoordinate.Zero;try{var w=WorldId.Create(id);if(_world.TryGetPointOfInterest(w,out var p)){position=p.Position;return true;}if(_world.TryGetLocation(w,out var l)){position=l.Position;return true;}}catch(ArgumentException){}return false;}
}
