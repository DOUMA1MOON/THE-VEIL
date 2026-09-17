using Game.NPC.Core;

namespace Game.NPC.Interfaces;

public interface INPCAppearanceProvider
{
    void ApplyAppearance(NPCController npc);
    string? GetBodyTypeResourceId(NPCController npc);
}
