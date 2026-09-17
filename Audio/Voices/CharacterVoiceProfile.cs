namespace Game.Audio.Voices
{
    public sealed record CharacterVoiceProfile(
        string CharacterId,
        string VoiceProfileId,
        string LanguageVoiceSetId,
        float Pitch = 1.0f,
        float SpeechRate = 1.0f);

    public static class CanonicalVoices
    {
        public static CharacterVoiceProfile Toa(string language) =>
            new("toa", "voice.toa.canonical", $"voice.toa.{language}");

        public static CharacterVoiceProfile Nexus(string language) =>
            new("nexus", "voice.nexus.canonical", $"voice.nexus.{language}");
    }
}
