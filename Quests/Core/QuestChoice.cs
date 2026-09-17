using Game.Quests.Conditions;
using Game.Quests.Effects;

namespace Game.Quests.Core;

public sealed class QuestChoice
{
    public string Id { get; }
    public string LocalizationKey { get; }
    public string? NextStageId { get; }
    public IReadOnlyList<QuestCondition> Conditions { get; }
    public IReadOnlyList<QuestEffect> Effects { get; }
    public QuestChoice(string id,string localizationKey,string? nextStageId,IEnumerable<QuestCondition>? conditions=null,IEnumerable<QuestEffect>? effects=null)
    {
        if(string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Choice id is required.",nameof(id));
        if(string.IsNullOrWhiteSpace(localizationKey)) throw new ArgumentException("Choice localization key is required.",nameof(localizationKey));
        Id=id;LocalizationKey=localizationKey;NextStageId=nextStageId;Conditions=(conditions??Array.Empty<QuestCondition>()).ToList();Effects=(effects??Array.Empty<QuestEffect>()).ToList();
    }
}
