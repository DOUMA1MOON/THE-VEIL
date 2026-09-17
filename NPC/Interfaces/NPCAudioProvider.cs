namespace Game.NPC.Interfaces;

public interface INPCAudioProvider
{
    void PlayVoice(string npcId, string voiceProfileId, string localizationKey);
    void PlayReaction(string npcId, string reactionKey);
    void PlayFootstep(string npcId, string surfaceKey);
}
