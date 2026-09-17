namespace Game.Characters.Data
{
    /// <summary>
    /// Canonical visual profiles for important story characters.
    /// These are engine-agnostic resource IDs and presentation constraints.
    /// Actual 3D meshes/materials/animations are supplied by the engine asset pipeline.
    /// </summary>
    public static class CanonicalCharacterVisualProfiles
    {
        public const string ToaProfileId = "character.visual.toa.canonical";
        public const string NexusProfileId = "character.visual.nexus.canonical";

        public static CharacterVisualData CreateToa()
        {
            return new CharacterVisualData
            {
                FaceResourceId = "asset.character.toa.face.canonical",
                HairResourceId = "asset.character.toa.hair.long.dark",
                SkinResourceId = "asset.character.toa.skin.natural",
                OutfitResourceId = "asset.character.toa.outfit.black.traditional",
                OutfitSetResourceId = "asset.character.toa.outfitset.canonical",
                FootwearResourceId = "asset.character.toa.footwear.dark",
                EquipmentResourceId = "asset.character.toa.equipment.canonical",
                DamageVariantResourceId = "asset.character.toa.damage"
            };
        }

        public static CharacterVisualData CreateNexus()
        {
            return new CharacterVisualData
            {
                FaceResourceId = "asset.character.nexus.head.closed.canonical",
                HairResourceId = "asset.character.nexus.none",
                SkinResourceId = "asset.character.nexus.synthetic",
                OutfitResourceId = "asset.character.nexus.armor.dark.canonical",
                OutfitSetResourceId = "asset.character.nexus.armor.set.canonical",
                FootwearResourceId = "asset.character.nexus.feet.dark.technical",
                ArmorResourceId = "asset.character.nexus.armor.canonical",
                EquipmentResourceId = "asset.character.nexus.equipment.canonical",
                DamageVariantResourceId = "asset.character.nexus.damage"
            };
        }
    }
}
