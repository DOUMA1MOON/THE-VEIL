using Game.World.Core; using Game.Inventory.Interfaces;
namespace Game.Inventory.Integration;
public sealed class WorldIntegration
{
    private readonly IWorldReadService _world; public WorldIntegration(IWorldReadService world)=>_world=world??throw new ArgumentNullException(nameof(world));
    public bool IsKnownWorldObject(string id){if(string.IsNullOrWhiteSpace(id))return false;try{var w=WorldId.Create(id);return _world.TryGetRegion(w,out _)||_world.TryGetLocation(w,out _)||_world.TryGetPointOfInterest(w,out _);}catch(ArgumentException){return false;}}
}
