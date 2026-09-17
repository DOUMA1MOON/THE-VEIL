using System;
using System.Globalization;
using Game.Inventory.Items;
using Game.Inventory.Interfaces;
namespace Game.Inventory.Core;

public readonly record struct ItemUseResult(bool Success,int ConsumedQuantity,string? ResultKey);

public static class ItemUseSystem
{
    public static bool CanUse(IInventory inventory,string actorId,ItemInstance item,IInventoryCharacterProvider? character,out ItemUseResult result)
    {
        result=new(false,0,null);
        if(item is null||string.IsNullOrWhiteSpace(actorId)||!string.Equals(actorId,inventory.ContainerId,StringComparison.Ordinal)) { result=new(false,0,"inventory.use.invalid_actor"); return false; }
        if(item.Definition.ItemType is not ItemType.Consumable and not ItemType.Medical) { result=new(false,0,"inventory.use.not_supported"); return false; }
        if(character is null||!character.IsAvailable||!string.Equals(character.CharacterId,actorId,StringComparison.Ordinal)) { result=new(false,0,"inventory.use.character_provider_missing"); return false; }
        var health=ParsePositive(item,"healthRestore");
        var stamina=ParsePositive(item,"staminaRestore");
        if(item.Definition.ItemType==ItemType.Medical&&!health.HasValue&&!stamina.HasValue) { result=new(false,0,"inventory.use.invalid_medical_data"); return false; }
        if(health.HasValue || stamina.HasValue)
        {
            if(character is not IInventoryEffectTransactionProvider tx || !tx.CanApplyRestore(health ?? 0f,stamina ?? 0f)) { result=new(false,0,"inventory.use.effects_not_transactional"); return false; }
        }
        result=new(true,0,"inventory.use.preflight_ok"); return true;
    }

    public static ItemUseResult Apply(IInventory inventory,string actorId,ItemInstance item,IInventoryCharacterProvider? character,bool removeOnUse)
    {
        if(!CanUse(inventory,actorId,item,character,out var check))return check;
        var health=ParsePositive(item,"healthRestore")??0f; var stamina=ParsePositive(item,"staminaRestore")??0f;
        if(health>0 || stamina>0)
        {
            if(character is not IInventoryEffectTransactionProvider tx || !tx.TryApplyRestore(health,stamina)) return new(false,0,"inventory.use.effects_failed");
        }
        return new(true,removeOnUse?1:0,"inventory.use.success");
    }

    public static ItemUseResult Use(IInventory inventory,string actorId,ItemInstance item,IInventoryCharacterProvider? character)
    {
        var remove=true;
        if(item.CustomData.TryGetValue("removeOnUse",out var raw)&&bool.TryParse(raw,out var parsed))remove=parsed;
        return Apply(inventory,actorId,item,character,remove);
    }
    private static float? ParsePositive(ItemInstance item,string key){if(!item.CustomData.TryGetValue(key,out var raw)||!float.TryParse(raw,NumberStyles.Float,CultureInfo.InvariantCulture,out var value)||value<=0||float.IsNaN(value)||float.IsInfinity(value))return null;return value;}
}
