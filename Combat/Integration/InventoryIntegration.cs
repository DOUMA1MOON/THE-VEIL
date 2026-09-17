using System;
using System.Collections.Generic;
using System.Linq;
using Game.Combat.Interfaces;
using Game.Combat.Weapons;
namespace Game.Combat.Integration;
public sealed class InventoryIntegration
{
    public ICombatWeaponProvider? WeaponProvider {get;}
    public ICombatEquipmentProvider? EquipmentProvider {get;}
    public InventoryIntegration(ICombatWeaponProvider? weaponProvider=null,ICombatEquipmentProvider? equipmentProvider=null)
    {WeaponProvider=weaponProvider;EquipmentProvider=equipmentProvider;}
}
