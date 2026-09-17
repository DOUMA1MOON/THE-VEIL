using Game.Quests.Core;

namespace Game.Quests.Tracking;

public sealed record QuestObjectiveView(string QuestId,string StageId,string ObjectiveId,int Progress,int Required,bool Completed,bool Hidden,string? TextKey);
public sealed class QuestTracker
{
    private readonly QuestManager _manager;
    public QuestTracker(QuestManager manager)=>_manager=manager??throw new ArgumentNullException(nameof(manager));
    public IReadOnlyList<QuestObjectiveView> GetVisibleObjectives(string questId)
    {
        if(!_manager.TryGetState(questId,out var state)||state.Status!=QuestStateStatus.Active)return [];
        if(!_manager.TryGetQuest(questId,out var quest))return [];
        if(state.CurrentStageIndex < 0 || state.CurrentStageIndex >= quest.Stages.Count)return [];
        var stage=quest.Stages[state.CurrentStageIndex];var ss=state.GetCurrentStageState();
        if(stage.Hidden)return [];
        return stage.Objectives.Where(o=>o.Visibility==QuestVisibility.Visible).Select(o=>new QuestObjectiveView(questId,stage.Id,o.Id,ss.GetProgress(o.Id),o.RequiredCount,ss.IsComplete(o.Id),o.Visibility==QuestVisibility.Hidden,o.LocalizationKey)).ToList();
    }
}
