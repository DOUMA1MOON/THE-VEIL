using Game.Quests.Conditions;

namespace Game.Quests.Core;

public sealed class QuestStage
{
    public string Id { get; }
    public IReadOnlyList<QuestObjective> Objectives { get; }
    public QuestCompletionPolicy CompletionPolicy { get; }
    public IReadOnlyList<QuestCondition> EntryConditions { get; }
    public IReadOnlyList<QuestBranch> Branches { get; }
    public IReadOnlyList<QuestChoice> Choices { get; }
    public string? NextStageId { get; }
    public bool Hidden { get; }
    public QuestStage(string id, IEnumerable<QuestObjective> objectives, string? nextStageId = null,
        QuestCompletionPolicy completionPolicy = QuestCompletionPolicy.AllObjectives,
        IEnumerable<QuestCondition>? entryConditions = null, IEnumerable<QuestBranch>? branches = null, IEnumerable<QuestChoice>? choices = null, bool hidden = false)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Stage id is required.", nameof(id));
        var list=(objectives??throw new ArgumentNullException(nameof(objectives))).ToList();
        if (list.Count==0) throw new ArgumentException("A stage needs at least one objective.",nameof(objectives));
        var ids=list.Select(x=>x.Id).ToList();
        if (ids.Count!=ids.Distinct(StringComparer.Ordinal).Count()) throw new ArgumentException("Objective ids must be unique.");
        Id=id; Objectives=list; NextStageId=nextStageId; CompletionPolicy=completionPolicy;
        EntryConditions=(entryConditions??Array.Empty<QuestCondition>()).ToList();
        Branches=(branches??Array.Empty<QuestBranch>()).ToList(); Choices=(choices??Array.Empty<QuestChoice>()).ToList(); Hidden=hidden;
        if(Branches.Select(x=>x.Id).Distinct(StringComparer.Ordinal).Count()!=Branches.Count) throw new ArgumentException("Branch ids must be unique.");
        if(Choices.Select(x=>x.Id).Distinct(StringComparer.Ordinal).Count()!=Choices.Count) throw new ArgumentException("Choice ids must be unique.");
    }
}
