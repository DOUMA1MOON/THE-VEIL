namespace Game.Inventory.Weapons;
public sealed record InventoryWeaponData(string InstanceId,string ItemId,string WeaponId,int CurrentMagazineAmmo=0,bool IsEquipped=false,IReadOnlyDictionary<string,string>? Attachments=null,string? AmmoTypeId=null,string? CustomState=null);
