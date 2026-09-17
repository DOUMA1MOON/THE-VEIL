using System.Collections.Generic;
using Game.World.Core;

namespace Game.Combat.Targeting;

public interface ITargetQueryProvider
{
    IEnumerable<string> Query(WorldCoordinate origin, float radius);
}
