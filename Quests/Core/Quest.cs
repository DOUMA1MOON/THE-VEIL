using Game.Quests.Conditions;
using Game.Quests.Effects;
using Game.Quests.Localization;

namespace Game.Quests.Core;

public sealed class Quest
{
    public string Id { get; }
    public QuestType Type { get; }
    public QuestVisibility Visibility { get; }
    public string TitleKey { get; }
    public string DescriptionKey { get; }
    public IReadOnlyList<QuestCondition> StartConditions { get; }
    public IReadOnlyList<string> PrerequisiteQuestIds { get; }
    public IReadOnlyList<string> IssuerNpcIds { get; }
    public IReadOnlyList<QuestStage> Stages { get; }
    public IReadOnlyList<QuestReward> CompletionRewards { get; }
    public IReadOnlyList<QuestReward> FailureRewards { get; }
    public IReadOnlyList<QuestEffect> OnStartEffects { get; }
    public IReadOnlyList<QuestEffect> OnCompleteEffects { get; }
    public IReadOnlyList<QuestEffect> OnFailEffects { get; }
    public Quest(string id, QuestType type, string titleKey, string descriptionKey, IEnumerable<QuestStage> stages,
        IEnumerable<QuestCondition>? startConditions=null, IEnumerable<string>? prerequisiteQuestIds=null,
        IEnumerable<string>? issuerNpcIds=null, QuestVisibility visibility=QuestVisibility.Visible, IEnumerable<QuestReward>? completionRewards=null,
        IEnumerable<QuestReward>? failureRewards=null, IEnumerable<QuestEffect>? onStartEffects=null,
        IEnumerable<QuestEffect>? onCompleteEffects=null, IEnumerable<QuestEffect>? onFailEffects=null)
    {
        if (string.IsNullOrWhiteSpace(id)||string.IsNullOrWhiteSpace(titleKey)||string.IsNullOrWhiteSpace(descriptionKey))
            throw new ArgumentException("Quest id and localization keys are required.");
        var stageList=(stages??throw new ArgumentNullException(nameof(stages))).ToList();
        if(stageList.Count==0) throw new ArgumentException("A quest needs at least one stage.",nameof(stages));
        if(stageList.Select(x=>x.Id).Distinct(StringComparer.Ordinal).Count()!=stageList.Count) throw new ArgumentException("Stage ids must be unique.");
        Id=id; Type=type; TitleKey=titleKey; DescriptionKey=descriptionKey; Visibility=visibility; Stages=stageList;
        StartConditions=(startConditions??Array.Empty<QuestCondition>()).ToList();
        PrerequisiteQuestIds=(prerequisiteQuestIds??Array.Empty<string>()).Where(x=>!string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.Ordinal).ToList();
        IssuerNpcIds=(issuerNpcIds??Array.Empty<string>()).Where(x=>!string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.Ordinal).ToList();
        CompletionRewards=(completionRewards??Array.Empty<QuestReward>()).ToList();
        FailureRewards=(failureRewards??Array.Empty<QuestReward>()).ToList();
        OnStartEffects=(onStartEffects??Array.Empty<QuestEffect>()).ToList();
        OnCompleteEffects=(onCompleteEffects??Array.Empty<QuestEffect>()).ToList();
        OnFailEffects=(onFailEffects??Array.Empty<QuestEffect>()).ToList();
        ValidateReferences();
    }

    private void ValidateReferences()
    {
        var ids = Stages.Select(s => s.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var stage in Stages)
        {
            if (stage.NextStageId is not null && !ids.Contains(stage.NextStageId))
                throw new ArgumentException($"Stage '{stage.Id}' references missing next stage '{stage.NextStageId}'.");

            var objectiveIds = stage.Objectives.Select(o => o.Id).ToList();
            if (objectiveIds.Count != objectiveIds.Distinct(StringComparer.Ordinal).Count())
                throw new ArgumentException($"Objective ids must be unique within stage '{stage.Id}'.");

            var choiceIds = stage.Choices.Select(c => c.Id).ToList();
            if (choiceIds.Count != choiceIds.Distinct(StringComparer.Ordinal).Count())
                throw new ArgumentException($"Choice ids must be unique within stage '{stage.Id}'.");

            var branchIds = stage.Branches.Select(b => b.Id).ToList();
            if (branchIds.Count != branchIds.Distinct(StringComparer.Ordinal).Count())
                throw new ArgumentException($"Branch ids must be unique within stage '{stage.Id}'.");

            foreach (var branch in stage.Branches)
                if (branch.NextStageId is not null && !ids.Contains(branch.NextStageId))
                    throw new ArgumentException($"Branch '{branch.Id}' references missing stage '{branch.NextStageId}'.");

            foreach (var choice in stage.Choices)
                if (choice.NextStageId is not null && !ids.Contains(choice.NextStageId))
                    throw new ArgumentException($"Choice '{choice.Id}' references missing stage '{choice.NextStageId}'.");

            if (stage.Choices.Count > 0 && stage.Branches.Count > 0)
                throw new ArgumentException($"Stage '{stage.Id}' cannot define both player choices and automatic branches.");

            var makeChoiceObjectives = stage.Objectives.Where(o => o.Type == ObjectiveType.MakeChoice).ToList();
            foreach (var objective in makeChoiceObjectives)
                if (!string.IsNullOrWhiteSpace(objective.TargetId) && !choiceIds.Contains(objective.TargetId, StringComparer.Ordinal))
                    throw new ArgumentException($"MakeChoice objective '{objective.Id}' references missing choice '{objective.TargetId}'.");
        }

        foreach (var prerequisite in PrerequisiteQuestIds)
            if (string.Equals(prerequisite, Id, StringComparison.Ordinal))
                throw new ArgumentException("A quest cannot require itself as a prerequisite.");

        foreach (var reward in CompletionRewards.Concat(FailureRewards))
            if (reward is null || string.IsNullOrWhiteSpace(reward.Id))
                throw new ArgumentException("Quest reward ids are required.");

        var rewardIds = CompletionRewards.Concat(FailureRewards).Select(r => r.Id).ToList();
        if (rewardIds.Count != rewardIds.Distinct(StringComparer.Ordinal).Count())
            throw new ArgumentException("Reward ids must be unique within a quest.");
    }
}
