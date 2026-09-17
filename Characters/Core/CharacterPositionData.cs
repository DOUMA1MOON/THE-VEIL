using System;
using System.Text.RegularExpressions;

namespace Game.Characters.Core
{
    public readonly struct CharacterPositionData
    {
        public string RegionId { get; }
        public string LocationId { get; }
        public string? PointOfInterestId { get; }
        public SurfaceType Surface { get; }

        public CharacterPositionData(string regionId, string locationId, string? pointOfInterestId, SurfaceType surface)
        {
            RegionId = StableId.Require(regionId, nameof(regionId));
            LocationId = StableId.Require(locationId, nameof(locationId));
            PointOfInterestId = string.IsNullOrWhiteSpace(pointOfInterestId)
                ? null
                : StableId.Require(pointOfInterestId, nameof(pointOfInterestId));
            Surface = surface;
        }

        /// <summary>
        /// Re-validates the immutable position data and returns the validated value.
        /// Kept as part of the existing Character API contract.
        /// </summary>
        public CharacterPositionData Validate()
        {
            var regionId = StableId.Require(RegionId, nameof(RegionId));
            var locationId = StableId.Require(LocationId, nameof(LocationId));
            var pointOfInterestId = string.IsNullOrWhiteSpace(PointOfInterestId)
                ? null
                : StableId.Require(PointOfInterestId, nameof(PointOfInterestId));

            if (!Enum.IsDefined(typeof(SurfaceType), Surface))
                throw new ArgumentOutOfRangeException(nameof(Surface), "Unknown surface type.");

            return new CharacterPositionData(regionId, locationId, pointOfInterestId, Surface);
        }
    }

    public enum SurfaceType
    {
        Unknown,
        Asphalt,
        Concrete,
        Ground,
        Grass,
        Sand,
        Snow,
        Mud,
        Rock,
        Wood,
        Water
    }

    internal static class StableId
    {
        private static readonly Regex Pattern = new Regex("^[a-z0-9]+(?:_[a-z0-9]+)*$", RegexOptions.Compiled);

        public static string Require(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value) || !Pattern.IsMatch(value))
                throw new ArgumentException("Stable IDs must use lowercase letters, numbers, and underscores.", parameterName);
            return value;
        }
    }

    internal static class LocalizationKey
    {
        private static readonly Regex Pattern = new Regex("^[a-z0-9]+(?:[._-][a-z0-9]+)*$", RegexOptions.Compiled);

        public static string Require(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value) || !Pattern.IsMatch(value))
                throw new ArgumentException("Localization keys must use lowercase letters, numbers, dots, hyphens, and underscores.", parameterName);
            return value;
        }
    }
}
