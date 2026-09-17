using System;
namespace Game.Inventory.Items;
public sealed class ItemDefinition
{
    public string ItemId { get; } public ItemType ItemType { get; } public ItemCategory Category { get; }
    public string DisplayNameKey { get; } public string DescriptionKey { get; } public string? IconId { get; }
    public bool Stackable { get; } public int MaxStack { get; } public float Weight { get; } public int Value { get; } public ItemRarity Rarity { get; }
    public bool HasDurability { get; } public float MaxDurability { get; } public bool IsQuestItem { get; } public bool IsStoryItem { get; } public bool IsRemovable { get; } public bool IsDroppable { get; }
    public ItemDefinition(string itemId,ItemType itemType,ItemCategory category,string displayNameKey,string descriptionKey,string? iconId,bool stackable,int maxStack,float weight,int value,ItemRarity rarity,bool hasDurability=false,float maxDurability=0f,bool isQuestItem=false,bool isStoryItem=false,bool isRemovable=true,bool isDroppable=true)
    {
        ItemId=Require(itemId,nameof(itemId)); ItemType=itemType; Category=category; DisplayNameKey=Require(displayNameKey,nameof(displayNameKey)); DescriptionKey=Require(descriptionKey,nameof(descriptionKey)); IconId=string.IsNullOrWhiteSpace(iconId)?null:iconId.Trim();
        if(maxStack<1)throw new ArgumentOutOfRangeException(nameof(maxStack)); if(float.IsNaN(weight)||float.IsInfinity(weight)||weight<0)throw new ArgumentOutOfRangeException(nameof(weight)); if(value<0)throw new ArgumentOutOfRangeException(nameof(value)); if(weight>0&&weight*(stackable?maxStack:1)>float.MaxValue)throw new ArgumentOutOfRangeException(nameof(weight),"Maximum stack weight must be finite.");
        Stackable=stackable; MaxStack=stackable?maxStack:1; Weight=weight; Value=value; Rarity=rarity; HasDurability=hasDurability;
        if(hasDurability&&(float.IsNaN(maxDurability)||float.IsInfinity(maxDurability)||maxDurability<=0))throw new ArgumentOutOfRangeException(nameof(maxDurability));
        MaxDurability=hasDurability?maxDurability:0f; IsQuestItem=isQuestItem; IsStoryItem=isStoryItem; IsRemovable=isRemovable; IsDroppable=isDroppable;
    }
    private static string Require(string value,string name)=>string.IsNullOrWhiteSpace(value)?throw new ArgumentException("Value is required.",name):value.Trim();
}
