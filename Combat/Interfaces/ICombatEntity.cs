using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Interfaces;
public interface ICombatEntity
{
    string EntityId { get; }
    bool IsAvailable { get; }
    Game.World.Core.WorldCoordinate Position { get; }
}
