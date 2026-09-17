using System;
using Game.NPC.Core;
using Game.NPC.Interfaces;

namespace Game.NPC.Integration;

public sealed class AnimationIntegration
{
    private readonly INPCAnimationProvider _provider;
    public AnimationIntegration(INPCAnimationProvider provider) => _provider = provider ?? throw new ArgumentNullException(nameof(provider));
    public string GetAnimationKey(NPCController npc) => _provider.GetAnimationKey(npc.State);
}
