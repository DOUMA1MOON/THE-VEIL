using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Data;
public sealed record CombatSaveData(
    string EntityId,
    string? EquippedWeaponId,
    IReadOnlyList<string> UnlockedAbilities,
    IReadOnlyList<string> PermanentUpgrades,
    IReadOnlyList<string> PersistentStatuses,
    string? StoryCombatState = null);
