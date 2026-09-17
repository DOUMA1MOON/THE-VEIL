using Game.Dialogue.Services;
using Game.World.Core;

namespace Game.Dialogue.Integration.World;

public sealed class WorldDialogueState : IDialogueWorldState
{
    private readonly IWorldReadService _world;
    private readonly HashSet<string> _flags = new(StringComparer.Ordinal);
    private readonly HashSet<string> _events = new(StringComparer.Ordinal);
    private string? _currentLocationId;
    public WorldDialogueState(IWorldReadService world) => _world = world ?? throw new ArgumentNullException(nameof(world));
    public void SetCurrentLocation(string? locationId) => _currentLocationId = locationId;
    public bool IsLocation(string locationId) => string.Equals(_currentLocationId, locationId, StringComparison.Ordinal);
    public bool HasFlag(string key) => _flags.Contains(key);
    public void SetFlag(string key, bool value) { if (value) _flags.Add(key); else _flags.Remove(key); }
    public void EmitWorldEvent(string eventId) => _events.Add(eventId);
    public bool HasEvent(string eventId) => _events.Contains(eventId);
    public bool Exists(string id)
    {
        try { var wid = WorldId.Create(id); return _world.TryGetLocation(wid, out _) || _world.TryGetRegion(wid, out _) || _world.TryGetPointOfInterest(wid, out _); }
        catch (ArgumentException) { return false; }
    }
}