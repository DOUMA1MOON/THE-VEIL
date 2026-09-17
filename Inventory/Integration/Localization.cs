namespace Game.Inventory.Integration;
public static class InventoryLocalizationKeys
{
    public const string Prefix="inventory.";
    public static string ItemName(string id)=>$"item.name.{id}"; public static string ItemDescription(string id)=>$"item.description.{id}"; public static string Category(string id)=>$"item.category.{id}"; public static string Type(string id)=>$"item.type.{id}";
    public const string Inventory="inventory."; public const string Equipment="equipment."; public const string Container="container."; public const string Pickup="pickup."; public const string Drop="drop."; public const string Use="use."; public const string Equip="equip."; public const string Unequip="unequip."; public const string NotEnoughSpace="notEnoughSpace."; public const string NotEnoughAmmo="notEnoughAmmo.";
}
