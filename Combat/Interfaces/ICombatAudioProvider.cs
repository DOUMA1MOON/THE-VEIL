using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Interfaces;
public interface ICombatAudioProvider
{
    void Play(string eventId, string sourceId, string? targetId = null);
}
