using Game.Characters.Core;

namespace Game.Characters.Data
{
    // Stable-value DTO for a future SaveSystem. Serialization/versioning/storage stay outside Characters.
    public sealed class CharacterSaveData
    {
        public string CharacterId { get; init; } = string.Empty;
        public float X { get; init; }
        public float Y { get; init; }
        public float Z { get; init; }
        public float Pitch { get; init; }
        public float Yaw { get; init; }
        public float Roll { get; init; }

        public string RegionId { get; init; } = string.Empty;
        public string LocationId { get; init; } = string.Empty;
        public string? PointOfInterestId { get; init; }

        public float CurrentHealth { get; init; }
        public float CurrentStamina { get; init; }
        public CharacterState State { get; init; }
        public bool IsAvailable { get; init; } = true;

        public string? FaceResourceId { get; init; }
        public string? HairResourceId { get; init; }
        public string? EyeResourceId { get; init; }
        public string? SkinResourceId { get; init; }
        public string? OutfitResourceId { get; init; }
        public string? OutfitSetResourceId { get; init; }
        public string? FootwearResourceId { get; init; }
        public string? AccessoriesResourceId { get; init; }
        public string? ArmorResourceId { get; init; }
        public string? EquipmentResourceId { get; init; }
        public string? DamageVariantResourceId { get; init; }
    }
}
