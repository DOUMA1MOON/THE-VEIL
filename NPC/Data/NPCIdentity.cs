using System;
using System.Text.RegularExpressions;
using Game.Characters.Data;
namespace Game.NPC.Data;

public sealed record NPCIdentity
{
    public string NpcId { get; init; }
    public string CharacterNameLocalizationKey { get; init; }
    public string DescriptionLocalizationKey { get; init; }
    public int Age { get; init; }
    public CharacterGender Gender { get; init; }
    public string ProfessionLocalizationKey { get; init; }
    public string RoleLocalizationKey { get; init; }
    public string? FactionId { get; init; }
    public string? SettlementId { get; init; }
    public string? VoiceProfileId { get; init; }

    private static readonly Regex StableIdPattern = new("^[a-z0-9]+(?:_[a-z0-9]+)*$", RegexOptions.Compiled);
    private static readonly Regex LocalizationPattern = new("^[a-z0-9]+(?:[._-][a-z0-9]+)*$", RegexOptions.Compiled);

    public NPCIdentity(string npcId, string characterNameLocalizationKey, string descriptionLocalizationKey, int age, CharacterGender gender,
        string professionLocalizationKey, string roleLocalizationKey, string? factionId = null, string? settlementId = null, string? voiceProfileId = null)
    {
        RequireId(npcId, nameof(npcId));
        RequireLocalization(characterNameLocalizationKey, nameof(characterNameLocalizationKey));
        RequireLocalization(descriptionLocalizationKey, nameof(descriptionLocalizationKey));
        RequireLocalization(professionLocalizationKey, nameof(professionLocalizationKey));
        RequireLocalization(roleLocalizationKey, nameof(roleLocalizationKey));
        if (age < 0) throw new ArgumentOutOfRangeException(nameof(age));
        NpcId = npcId; CharacterNameLocalizationKey = characterNameLocalizationKey; DescriptionLocalizationKey = descriptionLocalizationKey;
        Age = age; Gender = gender; ProfessionLocalizationKey = professionLocalizationKey; RoleLocalizationKey = roleLocalizationKey;
        FactionId = factionId; SettlementId = settlementId; VoiceProfileId = voiceProfileId;
    }

    public void Deconstruct(out string npcId, out string characterNameLocalizationKey, out string descriptionLocalizationKey, out int age, out CharacterGender gender,
        out string professionLocalizationKey, out string roleLocalizationKey, out string? factionId, out string? settlementId, out string? voiceProfileId)
    {
        npcId = NpcId; characterNameLocalizationKey = CharacterNameLocalizationKey; descriptionLocalizationKey = DescriptionLocalizationKey; age = Age; gender = Gender;
        professionLocalizationKey = ProfessionLocalizationKey; roleLocalizationKey = RoleLocalizationKey; factionId = FactionId; settlementId = SettlementId; voiceProfileId = VoiceProfileId;
    }

    private static void RequireId(string v, string n) { if (string.IsNullOrWhiteSpace(v) || !StableIdPattern.IsMatch(v)) throw new ArgumentException("Stable IDs must use lowercase letters, numbers, and underscores.", n); }
    private static void RequireLocalization(string v, string n) { if (string.IsNullOrWhiteSpace(v) || !LocalizationPattern.IsMatch(v)) throw new ArgumentException("Localization keys must use lowercase letters, numbers, dots, hyphens, and underscores.", n); }
}
