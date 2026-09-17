using System;
using Game.NPC.Interfaces;
namespace Game.NPC.Integration;
public sealed class QuestIntegration
{
    private readonly INPCQuestProvider _provider;
    public QuestIntegration(INPCQuestProvider provider)=>_provider=provider??throw new ArgumentNullException(nameof(provider));
    public IReadOnlyList<string> GetAvailable(NPCQuestContext context)=>_provider.GetAvailableQuestIds(context);
    public bool CanReceive(string questId,NPCQuestContext context)=>_provider.CanReceiveQuest(questId,context);
}
