using System;
using Game.NPC.Core;
using Game.NPC.Interfaces;

namespace Game.NPC.Integration;

public sealed class AudioIntegration
{
    private readonly INPCAudioProvider _audio;
    public AudioIntegration(INPCAudioProvider audio)=>_audio=audio??throw new ArgumentNullException(nameof(audio));
    public void Speak(NPCController npc,string localizationKey)
    {
        if (string.IsNullOrWhiteSpace(npc.Data.Identity.VoiceProfileId)) return;
        _audio.PlayVoice(npc.Data.Identity.NpcId,npc.Data.Identity.VoiceProfileId,localizationKey);
    }
    public void React(NPCController npc,string reactionKey)=>_audio.PlayReaction(npc.Data.Identity.NpcId,reactionKey);
    public void Footstep(NPCController npc,string surfaceKey)=>_audio.PlayFootstep(npc.Data.Identity.NpcId,surfaceKey);
}
