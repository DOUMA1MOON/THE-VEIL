namespace Game.NPC.Data;

public sealed record NPCAppearance(
    string? BodyTypeResourceId = null,
    string? FaceResourceId = null,
    string? HairResourceId = null,
    string? EyeResourceId = null,
    string? SkinResourceId = null,
    string? ClothingResourceId = null,
    string? OutfitSetResourceId = null,
    string? FootwearResourceId = null,
    string? AccessoriesResourceId = null,
    string? ArmorResourceId = null,
    string? EquipmentResourceId = null);
