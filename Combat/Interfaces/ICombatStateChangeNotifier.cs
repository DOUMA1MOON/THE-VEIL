using System;
using Game.Combat.Core;

namespace Game.Combat.Interfaces;

/// <summary>Event bridge from authoritative Characters/NPC state into the Combat mirror.</summary>
public interface ICombatStateChangeNotifier
{
    event Action<CombatState>? CombatStateChanged;
}
