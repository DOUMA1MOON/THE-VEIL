using Game.Quests.Conditions;
using Game.Quests.Effects;

namespace Game.Quests.Core;

public sealed class QuestBranch
{
    public string Id { get; }
    public string? NextStageId { get; }
    public IReadOnlyList<QuestCondition> Conditions { get; }
    public IReadOnlyList<QuestEffect> Effects { get; }
    public QuestBranch(string id,string? nextStageId,IEnumerable<QuestCondition>? conditions=null,IEnumerable<QuestEffect>? effects=null)
    {if(string.IsNullOrWhiteSpace(id))throw new ArgumentException("Branch id is required.",nameof(id));Id=id;NextStageId=nextStageId;Conditions=(conditions??Array.Empty<QuestCondition>()).ToList();Effects=(effects??Array.Empty<QuestEffect>()).ToList();}
}
