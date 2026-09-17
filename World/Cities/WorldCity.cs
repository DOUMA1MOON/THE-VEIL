using Game.World.Core;
using Game.World.Locations;

namespace Game.World.Cities;

public sealed class WorldCity : WorldLocation
{
    public override LocationType Type => LocationType.City;
}
