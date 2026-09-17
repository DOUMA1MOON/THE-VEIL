using System;
using Game.Combat.Interfaces;
using Game.Combat.Weapons;
using Game.Inventory.Interfaces;
using Game.Inventory.Weapons;
using Game.Inventory.Items;
using Game.Inventory.Armor;
using Game.Inventory.Core;

namespace Game.Inventory.Integration;

/// <summary>Inventory owns item/ammo/equipment state; Combat owns combat behavior and timing.</summary>
public sealed class CombatIntegration : IInventoryWeaponProvider, IInventoryAmmoProvider, IInventoryEquipmentProvider, IDisposable
{
    private readonly InventoryManager _inventory;
    private readonly EquipmentSystem _equipment;
    private readonly IWeaponDefinitionResolver _weapons;
    private readonly IArmorDefinitionResolver? _armorDefinitions;
    private readonly Dictionary<string,int> _magazines = new(StringComparer.Ordinal);
    private readonly Dictionary<string,string> _activeWeapons = new(StringComparer.Ordinal);
    private readonly Dictionary<string,string> _reloadTransactions = new(StringComparer.Ordinal); // entity|weaponInstance -> instance

    public CombatIntegration(InventoryManager inventory,IWeaponDefinitionResolver weaponDefinitions,IArmorDefinitionResolver? armorDefinitions=null)
    {
        _inventory=inventory??throw new ArgumentNullException(nameof(inventory));
        _equipment=inventory.Equipment;
        _weapons=weaponDefinitions??throw new ArgumentNullException(nameof(weaponDefinitions));
        _armorDefinitions=armorDefinitions;
        _inventory.Changed+=OnInventoryChanged;
        _equipment.Changed+=OnEquipmentChanged;
    }

    public string OwnerId=>_inventory.OwnerId;

    public bool TryGetCurrentWeapon(string entityId,out WeaponData weapon)
    {
        weapon=default!;
        if(!IsOwner(entityId)||!_activeWeapons.TryGetValue(entityId,out var instanceId)||!_inventory.TryGetItem(instanceId,out var item)||!IsEquippedWeapon(instanceId)) return false;
        return TryGetWeaponDefinition(item,out weapon);
    }

    internal string? GetActiveWeaponInstanceId(string entityId)=>_activeWeapons.TryGetValue(entityId,out var id)?id:null;

    public bool SetActiveWeapon(string entityId,string instanceId)
    {
        if(!IsOwner(entityId)||!_inventory.TryGetItem(instanceId,out var item)||item.Definition.ItemType!=ItemType.Weapon||!IsEquippedWeapon(instanceId)||!TryGetWeaponDefinition(item,out _))return false;
        _activeWeapons[entityId]=instanceId;
        return true;
    }

    public bool TryGetWeapon(string weaponId,out WeaponData weapon)=>_weapons.TryGetWeapon(weaponId,out weapon!);

    public int GetAmmo(string entityId,string weaponId)
    { var item=ResolveWeapon(entityId,weaponId);return item is not null?GetMagazine(item.InstanceId):0; }

    public int GetReserveAmmo(string entityId,string ammoTypeId)=>IsOwner(entityId)?_inventory.GetQuantity(ammoTypeId):0;

    public bool TryConsumeAmmo(string entityId,string weaponId,int amount)
    {
        if(!IsOwner(entityId)||amount<1)return false;var item=ResolveWeapon(entityId,weaponId);if(item is null)return false;var current=GetMagazine(item.InstanceId);if(current<amount)return false;_magazines[item.InstanceId]=current-amount;return true;
    }

    public bool TryRefundAmmo(string entityId,string weaponId,int amount)
    {
        if(!IsOwner(entityId)||amount<1)return false;var item=ResolveWeapon(entityId,weaponId);if(item is null||!TryGetWeaponDefinition(item,out var weapon))return false;var current=GetMagazine(item.InstanceId);if(current+amount>weapon.MagazineSize)return false;_magazines[item.InstanceId]=current+amount;return true;
    }

    public bool TryBeginReload(string entityId,string weaponId)
    {
        if(!IsOwner(entityId))return false;var item=ResolveWeapon(entityId,weaponId);if(item is null||!TryGetWeaponDefinition(item,out var weapon)||!TryAmmoType(item,out var ammoType))return false;
        if(_reloadTransactions.Keys.Any(k=>k.StartsWith(entityId+"|",StringComparison.Ordinal)))return false;
        var current=GetMagazine(item.InstanceId);if(current>=weapon.MagazineSize||_inventory.GetQuantity(ammoType)<=0)return false;
        return _reloadTransactions.TryAdd(ReloadKey(entityId,item.InstanceId),item.InstanceId);
    }

    public bool TryCompleteReload(string entityId,string weaponId)
    {
        if(!IsOwner(entityId))return false;
        var instanceId=FindReloadInstance(entityId,weaponId);
        if(instanceId is null)return false;
        var key=ReloadKey(entityId,instanceId);
        try
        {
            if(!_inventory.TryGetItem(instanceId,out var item)||!TryGetWeaponDefinition(item,out var weapon)||!TryAmmoType(item,out var ammoType)) return false;
            var current=GetMagazine(instanceId);var need=weapon.MagazineSize-current;var reserve=_inventory.GetQuantity(ammoType);var take=Math.Min(need,reserve);if(take<=0)return false;
            if(!_inventory.RemoveQuantity(ammoType,take,out var removed)||removed!=take)return false;
            _magazines[instanceId]=current+take;
            return true;
        }
        finally
        {
            // A completed reload and every failed/stale completion release the transaction.
            _reloadTransactions.Remove(key);
        }
    }

    public bool TryReload(string entityId,string weaponId)
    {
        if(!TryBeginReload(entityId,weaponId))return false;
        return TryCompleteReload(entityId,weaponId) || CancelReloadByWeaponId(entityId,weaponId);
    }

    public bool TryCancelReload(string entityId,string weaponId)=>IsOwner(entityId)&&CancelReloadByWeaponId(entityId,weaponId);

    public bool TryEquipWeapon(string entityId,string instanceId)
        => TryEquipWeapon(entityId,instanceId,EquipmentSlot.WeaponPrimary);

    public bool TryEquipWeapon(string entityId,string instanceId,EquipmentSlot slot)
    {
        if(slot is not (EquipmentSlot.WeaponPrimary or EquipmentSlot.WeaponSecondary or EquipmentSlot.Melee))return false;
        return TryEquip(entityId,instanceId,slot);
    }

    public bool TryUnequipWeapon(string entityId,string instanceId)
    {
        if(!IsOwner(entityId))return false;
        foreach(var slot in new[]{EquipmentSlot.WeaponPrimary,EquipmentSlot.WeaponSecondary,EquipmentSlot.Melee})
            if(_equipment.GetEquippedInstanceId(entityId,slot)==instanceId)return TryUnequip(entityId,slot);
        return false;
    }

    public IReadOnlyList<string> GetAvailableWeaponInstanceIds(string entityId)=>IsOwner(entityId)?_inventory.Items.Where(x=>x.Definition.ItemType==ItemType.Weapon).Select(x=>x.InstanceId).ToList():Array.Empty<string>();
    internal string? GetActiveWeaponInstanceId()=>GetActiveWeaponInstanceId(_inventory.OwnerId);
    internal bool TryGetMagazine(string instanceId,out int ammo)=>_magazines.TryGetValue(instanceId,out ammo);

    internal bool CanRestoreWeaponState(string instanceId,int ammo)
    {
        return ammo >= 0 && _inventory.TryGetItem(instanceId, out var item) && item.Definition.ItemType == ItemType.Weapon && TryGetWeaponDefinition(item, out var weapon) && ammo <= weapon.MagazineSize;
    }

    internal bool CanSetActiveWeapon(string? instanceId)
    {
        return string.IsNullOrWhiteSpace(instanceId) || (_inventory.TryGetItem(instanceId, out var item) && item.Definition.ItemType == ItemType.Weapon && IsEquippedWeapon(instanceId) && TryGetWeaponDefinition(item, out _));
    }

    internal void ClearActiveWeapon(string entityId) { if(IsOwner(entityId)) _activeWeapons.Remove(entityId); }

    internal bool SetMagazine(string instanceId,int ammo)
    {
        if(!CanRestoreWeaponState(instanceId,ammo))return false;_magazines[instanceId]=ammo;return true;
    }

    internal void ClearRuntimeState(){_magazines.Clear();_activeWeapons.Clear();_reloadTransactions.Clear();}
    public void Dispose(){_inventory.Changed-=OnInventoryChanged;_equipment.Changed-=OnEquipmentChanged;ClearRuntimeState();}

    private void OnInventoryChanged(InventoryEvent change)
    {
        if(change.Type!=InventoryEventType.Removed||string.IsNullOrWhiteSpace(change.InstanceId))return;
        if(change.Quantity>0&&_inventory.HasInstance(change.InstanceId))return; // partial stack removal does not destroy instance state
        _magazines.Remove(change.InstanceId);
        foreach(var key in _reloadTransactions.Where(x=>x.Value==change.InstanceId).Select(x=>x.Key).ToList())_reloadTransactions.Remove(key);
        if(_activeWeapons.TryGetValue(_inventory.OwnerId,out var active)&&active==change.InstanceId)_activeWeapons.Remove(_inventory.OwnerId);
    }

    private void OnEquipmentChanged(EquipmentSlot slot,string? previous,string? current)
    {
        if(slot is not (EquipmentSlot.WeaponPrimary or EquipmentSlot.WeaponSecondary or EquipmentSlot.Melee))return;
        if(previous is not null&&_activeWeapons.TryGetValue(_inventory.OwnerId,out var active)&&active==previous&&current!=previous) _activeWeapons.Remove(_inventory.OwnerId);
    }

    public bool TryGetArmor(string entityId,out Game.Combat.Defense.ArmorData armor)
    {
        armor=default!;if(!IsOwner(entityId)||_armorDefinitions is null||!_equipment.TryGetEquipped(EquipmentSlot.Armor,out var item)||item.Definition.ItemType!=ItemType.Armor)return false;
        var id=item.CustomData.TryGetValue("armorDefinitionId",out var custom)?custom:item.Definition.ItemId;return _armorDefinitions.TryGetArmor(id,out armor!);
    }

    public string? GetEquippedInstanceId(string entityId,EquipmentSlot slot)=>IsOwner(entityId)?_equipment.GetEquippedInstanceId(entityId,slot):null;
    public bool TryEquip(string entityId,string instanceId,EquipmentSlot slot)=>IsOwner(entityId)&&_equipment.TryEquip(entityId,instanceId,slot);
    public bool TryUnequip(string entityId,EquipmentSlot slot)=>IsOwner(entityId)&&_equipment.TryUnequip(entityId,slot);

    private ItemInstance? ResolveWeapon(string entityId,string weaponId)
    {
        if(!IsOwner(entityId)||!_activeWeapons.TryGetValue(entityId,out var instanceId)||!_inventory.TryGetItem(instanceId,out var item)||GetWeaponId(item)!=weaponId||!IsEquippedWeapon(instanceId))return null;return item;
    }
    private string? FindReloadInstance(string entityId,string weaponId)
    {
        foreach(var pair in _reloadTransactions.Where(x=>x.Key.StartsWith(entityId+"|",StringComparison.Ordinal)))
            if(_inventory.TryGetItem(pair.Value,out var item)&&GetWeaponId(item)==weaponId)return pair.Value;
        return null;
    }
    private bool CancelReloadByWeaponId(string entityId,string weaponId)
    { var instance=FindReloadInstance(entityId,weaponId);return instance is not null&&_reloadTransactions.Remove(ReloadKey(entityId,instance)); }
    private bool IsEquippedWeapon(string instanceId)=>_equipment.GetEquippedInstanceId(_inventory.OwnerId,EquipmentSlot.WeaponPrimary)==instanceId||_equipment.GetEquippedInstanceId(_inventory.OwnerId,EquipmentSlot.WeaponSecondary)==instanceId||_equipment.GetEquippedInstanceId(_inventory.OwnerId,EquipmentSlot.Melee)==instanceId;
    private bool TryGetWeaponDefinition(ItemInstance item,out WeaponData weapon)=>_weapons.TryGetWeapon(GetWeaponId(item),out weapon!);
    private static string GetWeaponId(ItemInstance item)=>item.CustomData.TryGetValue("weaponId",out var id)?id:item.Definition.ItemId;
    private static bool TryAmmoType(ItemInstance item,out string id){if(item.CustomData.TryGetValue("ammoTypeId",out id!)&&!string.IsNullOrWhiteSpace(id))return true;id=string.Empty;return false;}
    private int GetMagazine(string instanceId)=>_magazines.TryGetValue(instanceId,out var value)?value:0;
    private bool IsOwner(string entityId)=>string.Equals(entityId,_inventory.OwnerId,StringComparison.Ordinal);
    private static string ReloadKey(string entityId,string instanceId)=>entityId+"|"+instanceId;
}
