using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Interfaces;
public interface ICombatAnimationProvider
{
    void Play(string entityId, string animationId);
}
