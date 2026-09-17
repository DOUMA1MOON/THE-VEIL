using Game.World.Core;
using Game.World.Locations;

namespace Game.World.Villages;

public sealed class WorldVillage : WorldLocation
{
    public override LocationType Type => LocationType.Village;
}
