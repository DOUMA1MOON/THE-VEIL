using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Data;
public sealed record CombatDefinition(
    string DefinitionId,
    float AttackMultiplier = 1f,
    float DefenseModifier = 1f,
    float DistanceFalloff = 1f);
