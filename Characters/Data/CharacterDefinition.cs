using System;
using Game.Characters.Core;

namespace Game.Characters.Data
{
    public sealed class CharacterDefinition
    {
        public string CharacterId { get; }
        public string NameLocalizationKey { get; }
        public string DescriptionLocalizationKey { get; }
        public CharacterGender Gender { get; }
        public int Age { get; }
        public CharacterLocalizationKeys Localization { get; }

        public CharacterDefinition(
            string characterId,
            string nameLocalizationKey,
            string descriptionLocalizationKey,
            CharacterGender gender,
            int age,
            CharacterLocalizationKeys? localization = null)
        {
            CharacterId = StableId.Require(characterId, nameof(characterId));
            NameLocalizationKey = LocalizationKey.Require(nameLocalizationKey, nameof(nameLocalizationKey));
            DescriptionLocalizationKey = LocalizationKey.Require(descriptionLocalizationKey, nameof(descriptionLocalizationKey));
            Gender = gender;
            Age = Math.Max(0, age);
            Localization = localization ?? CharacterLocalizationKeys.Empty;
        }
    }

    public enum CharacterGender
    {
        Unspecified,
        Male,
        Female
    }
}
