using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Data;
public sealed class CombatConfig
{
    public CombatRules Rules { get; init; } = new();
    public System.TimeSpan EventRetention { get; init; } = System.TimeSpan.FromSeconds(30);
}
