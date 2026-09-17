using Game.NPC.Core;

namespace Game.NPC.Interfaces;

public interface INPCAnimationProvider
{
    string GetAnimationKey(NPCState state);
}
