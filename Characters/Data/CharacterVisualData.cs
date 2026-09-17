namespace Game.Characters.Data
{
    // Resource IDs only. Engine objects are resolved by a visual/rendering adapter.
    public sealed class CharacterVisualData
    {
        public string? FaceResourceId { get; set; }
        public string? HairResourceId { get; set; }
        public string? EyeResourceId { get; set; }
        public string? SkinResourceId { get; set; }
        public string? OutfitResourceId { get; set; }
        public string? OutfitSetResourceId { get; set; }
        public string? FootwearResourceId { get; set; }
        public string? AccessoriesResourceId { get; set; }
        public string? ArmorResourceId { get; set; }
        public string? EquipmentResourceId { get; set; }
        public string? DamageVariantResourceId { get; set; }
    }
}
