using Game.Quests.Conditions;
using Game.Quests.Effects;
using Game.Quests.Events;
using Game.Quests.Integrations;
using Game.Quests.Persistence;
using Game.Quests.Repository;
using Game.NPC.Interfaces;

namespace Game.Quests.Core;

public sealed class QuestManager
{
    private readonly IQuestRepository _repository;
    private readonly Dictionary<string, QuestState> _states = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _globalFlags = new(StringComparer.Ordinal);
    private readonly Dictionary<string, QuestValue> _globalVariables = new(StringComparer.Ordinal);
    private readonly IQuestInventory? _inventory; private readonly IQuestNpcService? _npcs; private readonly IQuestWorldService? _world;
    private readonly IQuestCharacterService? _character; private readonly IQuestReputationService? _reputation; private readonly IQuestEffectServices _effects;
    private readonly Dictionary<string, QuestStateSaveData> _orphanedStates = new(StringComparer.Ordinal);
    public event Action<string, QuestStateStatus>? QuestStateChanged;
    public event Action<string, string, int>? ObjectiveProgressed;

    public QuestManager(IQuestRepository repository, IQuestEffectServices effects, IQuestInventory? inventory = null,
        IQuestNpcService? npcs = null, IQuestWorldService? world = null, IQuestCharacterService? character = null,
        IQuestReputationService? reputation = null)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository)); _effects = effects ?? throw new ArgumentNullException(nameof(effects));
        _inventory = inventory; _npcs = npcs; _world = world; _character = character; _reputation = reputation;
        ValidateRepositoryGraph();
    }

    public bool TryGetQuest(string id, out Quest quest) => _repository.TryGet(id, out quest!);
    public bool TryGetState(string id, out QuestState state) => _states.TryGetValue(id, out state!);
    public IReadOnlyList<QuestState> GetStates() => _states.Values.ToList();
    public IReadOnlySet<string> CompletedQuestIds => _states.Values.Where(x => x.Status == QuestStateStatus.Completed).Select(x => x.QuestId).ToHashSet(StringComparer.Ordinal);
    public IReadOnlySet<string> ActiveQuestIds => _states.Values.Where(x => x.Status == QuestStateStatus.Active).Select(x => x.QuestId).ToHashSet(StringComparer.Ordinal);
    public IReadOnlyDictionary<string, string> GlobalFlags => _globalFlags;
    public IReadOnlyDictionary<string, QuestValue> GlobalVariables => _globalVariables;
    public bool HasGlobalFlag(string key) => _globalFlags.ContainsKey(key);
    public bool TryGetGlobalFlag(string key, out string value) => _globalFlags.TryGetValue(key, out value!);
    public bool TryGetGlobalVariable(string key, out QuestValue value) => _globalVariables.TryGetValue(key, out value);
    public void SetGlobalFlag(string key, string value = "true") => _globalFlags[key] = value;
    public void SetGlobalVariable(string key, QuestValue value) => _globalVariables[key] = value;

    public IReadOnlyList<string> GetAvailableQuestIdsForNpc(string npcId)
    {
        if (_npcs is null) return [];
        var providerIds = _npcs.GetAvailableQuestIds(npcId, CreateNpcContext(npcId));
        return providerIds.Where(id => _repository.TryGet(id, out var q) && q.IssuerNpcIds.Contains(npcId, StringComparer.Ordinal) && CanStart(id)).ToList();
    }

    public IReadOnlyList<QuestChoice> GetAvailableChoices(string questId)
    {
        if (!_states.TryGetValue(questId, out var state) || state.Status != QuestStateStatus.Active || !_repository.TryGet(questId, out var quest)) return [];
        if (state.CurrentStageIndex < 0 || state.CurrentStageIndex >= quest.Stages.Count) return [];
        var stage = quest.Stages[state.CurrentStageIndex]; var context = CreateContext(questId);
        var requiredObjectives = stage.Objectives.Where(o => !o.Optional && o.Type != ObjectiveType.MakeChoice).ToList();
        if (requiredObjectives.Any(o => !state.GetCurrentStageState().IsComplete(o.Id))) return [];
        return stage.Choices.Where(choice => choice.Conditions.All(c => c.Evaluate(context))).ToList();
    }

    public bool CanStart(string questId)
    {
        if (!_repository.TryGet(questId, out var quest)) return false;
        if (_states.TryGetValue(questId, out var existing) && existing.Status is QuestStateStatus.Active or QuestStateStatus.Completed) return false;
        if (quest.PrerequisiteQuestIds.Any(id => !CompletedQuestIds.Contains(id))) return false;
        if (!quest.StartConditions.All(c => c.Evaluate(CreateContext(questId)))) return false;
        return _npcs is null || quest.IssuerNpcIds.All(npcId => _npcs.CanReceiveQuest(npcId, questId, CreateNpcContext(npcId)));
    }

    public bool StartQuest(string questId)
    {
        if (!CanStart(questId) || !_repository.TryGet(questId, out var quest)) return false;
        if (quest.Stages.Count == 0) return false;
        var first = quest.Stages[0];
        if (!first.EntryConditions.All(c => c.Evaluate(CreateContext(questId)))) return false;
        var state = new QuestState(questId); state.Start(DateTimeOffset.UtcNow); _states[questId] = state;
        ApplyBatch(quest.OnStartEffects, state); NotifyNpc(quest, state); QuestStateChanged?.Invoke(questId, state.Status);
        TryAdvanceCompletedStage(quest, state); return true;
    }

    public bool AbandonQuest(string questId)
    {
        if (!_states.TryGetValue(questId, out var state) || state.Status != QuestStateStatus.Active || !_repository.TryGet(questId, out var quest)) return false;
        state.Abandon(DateTimeOffset.UtcNow); NotifyNpc(quest, state); QuestStateChanged?.Invoke(questId, state.Status); return true;
    }

    public bool FailQuest(string questId)
    {
        if (!_states.TryGetValue(questId, out var state) || state.Status != QuestStateStatus.Active || !_repository.TryGet(questId, out var quest)) return false;
        ApplyBatch(quest.OnFailEffects.Concat(quest.FailureRewards.SelectMany(r => r.Effects)), state); state.Fail(DateTimeOffset.UtcNow);
        NotifyNpc(quest, state); QuestStateChanged?.Invoke(quest.Id, state.Status); return true;
    }

    public bool HandleEvent(QuestEvent e)
    {
        if (e is null) throw new ArgumentNullException(nameof(e));
        return ProcessEventForActiveQuests(e, null);
    }

    private bool ProcessEventForActiveQuests(QuestEvent e, string? excludeQuestId)
    {
        var changed = false;
        foreach (var state in _states.Values.Where(x => x.Status == QuestStateStatus.Active && !string.Equals(x.QuestId, excludeQuestId, StringComparison.Ordinal)).ToList())
        {
            if (!_repository.TryGet(state.QuestId, out var quest)) continue;
            if (state.CurrentStageIndex < 0 || state.CurrentStageIndex >= quest.Stages.Count)
                throw new InvalidOperationException($"Active quest '{quest.Id}' has invalid current stage index {state.CurrentStageIndex}.");

            var stage = quest.Stages[state.CurrentStageIndex];
            var stageState = state.GetCurrentStageState();
            if (IsTargetDeathFailureEvent(e) && stage.Objectives.Any(o => o.FailOnTargetDeath && o.Type != ObjectiveType.DefeatTarget && o.Type != ObjectiveType.DefeatGroup && string.Equals(o.TargetId, e.TargetId, StringComparison.Ordinal)))
            {
                FailQuest(quest.Id);
                changed = true;
                continue;
            }

            var stageChanged = false;
            foreach (var objective in stage.Objectives)
            {
                if (stageState.IsComplete(objective.Id) || !objective.Matches(e)) continue;
                var amount = objective.ProgressMode == ObjectiveProgressMode.Boolean
                    ? objective.RequiredCount
                    : Math.Max(1, e.Quantity);
                stageState.AddProgress(objective.Id, amount, objective.RequiredCount);
                stageChanged = true;
                changed = true;
                ObjectiveProgressed?.Invoke(quest.Id, objective.Id, stageState.GetProgress(objective.Id));
            }
            if (stageChanged || IsStageComplete(stage, stageState))
                TryAdvanceCompletedStage(quest, state);
        }
        return changed;
    }

    public bool SelectChoice(string questId, string choiceId)
    {
        if (!_states.TryGetValue(questId, out var state) || state.Status != QuestStateStatus.Active || !_repository.TryGet(questId, out var quest)) return false;
        if (state.CurrentStageIndex < 0 || state.CurrentStageIndex >= quest.Stages.Count) return false;
        var stage = quest.Stages[state.CurrentStageIndex]; var choice = stage.Choices.FirstOrDefault(x => x.Id == choiceId);
        if (choice is null || !choice.Conditions.All(c => c.Evaluate(CreateContext(questId)))) return false;
        var requiredObjectives = stage.Objectives.Where(o => !o.Optional && o.Type != ObjectiveType.MakeChoice).ToList();
        var currentStageState = state.GetCurrentStageState();
        if (requiredObjectives.Any(o => !currentStageState.IsComplete(o.Id))) return false;
        foreach (var objective in stage.Objectives.Where(x => x.Type == ObjectiveType.MakeChoice && (string.IsNullOrWhiteSpace(x.TargetId) || x.TargetId == choiceId)))
            currentStageState.AddProgress(objective.Id, objective.RequiredCount, objective.RequiredCount);
        ApplyEffects(choice.Effects, state);
        // Broadcast the choice to other active quests after the choice is committed to this quest state.
        ProcessEventForActiveQuests(
            new QuestEvent(QuestEventType.ChoiceMade, choice.Id, quest.Id, 1, null, choice.Id),
            quest.Id);
        if (string.IsNullOrWhiteSpace(choice.NextStageId))
        {
            CompleteQuest(quest, state);
            return true;
        }
        return MoveToStage(quest, state, choice.NextStageId);
    }

    public QuestSaveData CaptureSave() => new(8, _states.Values.Select(x => x.Capture()).ToList(), new Dictionary<string, string>(_globalFlags, StringComparer.Ordinal), new Dictionary<string, QuestValue>(_globalVariables, StringComparer.Ordinal), _orphanedStates.Values.ToList());

    public void RestoreSave(QuestSaveData data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Version is < 2 or > 8) throw new InvalidOperationException($"Unsupported quest save version: {data.Version}.");
        var restoredStates = new Dictionary<string, QuestState>(StringComparer.Ordinal);
        var flags = new Dictionary<string, string>(StringComparer.Ordinal);
        var variables = new Dictionary<string, QuestValue>(StringComparer.Ordinal);
        var orphaned = new Dictionary<string, QuestStateSaveData>(StringComparer.Ordinal);
        if (data.GlobalFlags is not null) foreach (var flag in data.GlobalFlags) { ValidateSaveKey(flag.Key); flags.Add(flag.Key, flag.Value); }
        if (data.GlobalVariables is not null) foreach (var variable in data.GlobalVariables) { ValidateSaveKey(variable.Key); variables.Add(variable.Key, variable.Value); }
        var seenQuestIds = new HashSet<string>(StringComparer.Ordinal);
        var savedEntries = data.Quests.Concat(data.OrphanedQuests ?? Array.Empty<QuestStateSaveData>()).ToList();
        foreach (var saved in savedEntries)
        {
            if (!seenQuestIds.Add(saved.QuestId)) throw new InvalidOperationException($"Quest save contains duplicate quest '{saved.QuestId}'.");
            if (!_repository.TryGet(saved.QuestId, out var quest)) { orphaned[saved.QuestId] = saved; continue; }
            ValidateSavedState(saved, quest);
            restoredStates.Add(saved.QuestId, QuestState.Restore(saved));
        }
        _states.Clear(); _globalFlags.Clear(); _globalVariables.Clear(); _orphanedStates.Clear();
        foreach (var pair in restoredStates) _states.Add(pair.Key, pair.Value);
        foreach (var pair in flags) _globalFlags.Add(pair.Key, pair.Value);
        foreach (var pair in variables) _globalVariables.Add(pair.Key, pair.Value);
        foreach (var pair in orphaned) _orphanedStates.Add(pair.Key, pair.Value);
    }

    private static bool IsStageComplete(QuestStage stage, QuestStageState stageState)
    {
        return stage.CompletionPolicy == QuestCompletionPolicy.AllObjectives
            ? stage.Objectives.Where(x => !x.Optional).All(x => stageState.IsComplete(x.Id))
            : stage.Objectives.Any(x => stageState.IsComplete(x.Id));
    }

    private void TryAdvanceCompletedStage(Quest quest, QuestState state)
    {
        var visited = new HashSet<int>();
        while (state.Status == QuestStateStatus.Active && visited.Add(state.CurrentStageIndex))
        {
            var stage = quest.Stages[state.CurrentStageIndex];
            var stageState = state.GetCurrentStageState();
            if (!IsStageComplete(stage, stageState) || stage.Choices.Count > 0) return;
            var context = CreateContext(quest.Id);
            var branch = stage.Branches.FirstOrDefault(b => b.Conditions.All(c => c.Evaluate(context)));
            var next = branch?.NextStageId ?? stage.NextStageId;
            if (branch is not null) ApplyEffects(branch.Effects, state);
            if (string.IsNullOrWhiteSpace(next)) { CompleteQuest(quest, state); return; }
            var index = quest.Stages.ToList().FindIndex(x => x.Id == next);
            if (index < 0) throw new InvalidOperationException($"Quest '{quest.Id}' references missing stage '{next}'.");
            if (visited.Contains(index))
                throw new InvalidOperationException($"Quest '{quest.Id}' contains an automatic stage cycle involving '{quest.Stages[index].Id}'.");
            if (!quest.Stages[index].EntryConditions.All(c => c.Evaluate(CreateContext(quest.Id)))) return;
            state.SetStage(index);
            QuestStateChanged?.Invoke(quest.Id, state.Status);
        }
        if (state.Status == QuestStateStatus.Active && visited.Count > 0 && visited.Contains(state.CurrentStageIndex))
            throw new InvalidOperationException($"Quest '{quest.Id}' contains an automatic stage cycle at '{quest.Stages[state.CurrentStageIndex].Id}'.");
    }

    private bool MoveToStage(Quest quest, QuestState state, string nextStageId)
    {
        var index = quest.Stages.ToList().FindIndex(x => x.Id == nextStageId);
        if (index < 0) throw new InvalidOperationException($"Quest '{quest.Id}' references missing stage '{nextStageId}'.");
        var stage = quest.Stages[index];
        if (!stage.EntryConditions.All(c => c.Evaluate(CreateContext(quest.Id)))) return false;
        state.SetStage(index); QuestStateChanged?.Invoke(quest.Id, state.Status); TryAdvanceCompletedStage(quest, state); return true;
    }

    private bool CompleteQuest(Quest quest, QuestState state)
    {
        if (state.Status != QuestStateStatus.Active) return false;
        ApplyBatch(quest.OnCompleteEffects.Concat(quest.CompletionRewards.SelectMany(r => r.Effects)), state);
        state.Complete(DateTimeOffset.UtcNow);
        NotifyNpc(quest, state);
        QuestStateChanged?.Invoke(quest.Id, state.Status);

        // Publish completion after the state is durable. Process only other active quests
        // so the completing quest cannot consume its own completion event.
        var completionEvent = new QuestEvent(QuestEventType.QuestCompleted, quest.Id, Value: "completed");
        ProcessEventForActiveQuests(completionEvent, quest.Id);
        return true;
    }

    private QuestEvaluationContext CreateContext(string questId) => new(
        new QuestStateAccessor(
            id => _states.TryGetValue(id, out var s) && s.Status == QuestStateStatus.Completed,
            id => _states.TryGetValue(id, out var s) && s.Status == QuestStateStatus.Active,
            key => HasGlobalFlag(key) || (_states.TryGetValue(questId, out var s) && s.HasFlag(key)),
            key => TryGetGlobalVariable(key, out var global) ? global : (_states.TryGetValue(questId, out var s) && s.TryGetVariable(key, out var local) ? local : null)),
        _inventory, _npcs, _world, _character, _reputation);

    private void ApplyEffects(IEnumerable<QuestEffect> effects, QuestState state) => ApplyBatch(effects, state);
    private void ApplyRewards(IEnumerable<QuestReward> rewards, QuestState state) => ApplyBatch(rewards.SelectMany(r => r.Effects), state);
    private void ApplyBatch(IEnumerable<QuestEffect> effects, QuestState state)
    {
        var list = effects.ToList();
        if (list.Count == 0) return;
        var snapshot = state.Capture();
        var globalFlags = new Dictionary<string,string>(_globalFlags, StringComparer.Ordinal);
        var globalVariables = new Dictionary<string,QuestValue>(_globalVariables, StringComparer.Ordinal);
        IQuestEffectTransaction? transaction = null;
        try
        {
            if (_effects is IQuestEffectTransactionServices tx) transaction = tx.BeginTransaction();
            foreach (var effect in list) effect.Apply(new QuestEffectContext(state, new ManagerEffectServices(_effects, this)));
            transaction?.Commit();
            transaction?.Dispose();
        }
        catch
        {
            try { transaction?.Rollback(); } finally { transaction?.Dispose(); }
            var restored = QuestState.Restore(snapshot);
            _states[state.QuestId] = restored;
            _globalFlags.Clear(); foreach (var x in globalFlags) _globalFlags[x.Key] = x.Value;
            _globalVariables.Clear(); foreach (var x in globalVariables) _globalVariables[x.Key] = x.Value;
            throw;
        }
    }
    private void NotifyNpc(Quest quest, QuestState state)
    {
        if (_npcs is null) return;
        foreach (var npcId in quest.IssuerNpcIds)
            _npcs.NotifyQuestState(new[] { npcId }, quest.Id, state.Status, CreateNpcContext(npcId));
    }

    private NPCQuestContext CreateNpcContext(string? npcId = null)
    {
        var storyState = TryGetGlobalVariable("story_state", out var value) ? value.Raw : "";
        var reputation = _npcs is null || string.IsNullOrWhiteSpace(npcId) ? 0f : _npcs.GetReputation(npcId);
        return new(storyState, CompletedQuestIds, ActiveQuestIds, reputation);
    }
    private static bool IsTargetDeathFailureEvent(QuestEvent e) => e.Type == QuestEventType.CombatTargetDefeated && string.Equals(e.Value, "death", StringComparison.OrdinalIgnoreCase);

    private void ValidateRepositoryGraph()
    {
        var quests = _repository.GetAll();
        var ids = quests.Select(q => q.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var quest in quests)
        {
            var stageIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var stage in quest.Stages)
            {
                if (!stageIds.Add(stage.Id)) throw new InvalidOperationException($"Quest '{quest.Id}' contains duplicate stage '{stage.Id}'.");
                var objectiveIds = new HashSet<string>(StringComparer.Ordinal);
                foreach (var objective in stage.Objectives) if (!objectiveIds.Add(objective.Id)) throw new InvalidOperationException($"Quest '{quest.Id}' stage '{stage.Id}' contains duplicate objective '{objective.Id}'.");
                var choiceIds = new HashSet<string>(StringComparer.Ordinal);
                foreach (var choice in stage.Choices) if (!choiceIds.Add(choice.Id)) throw new InvalidOperationException($"Quest '{quest.Id}' stage '{stage.Id}' contains duplicate choice '{choice.Id}'.");
                var branchIds = new HashSet<string>(StringComparer.Ordinal);
                foreach (var branch in stage.Branches) if (!branchIds.Add(branch.Id)) throw new InvalidOperationException($"Quest '{quest.Id}' stage '{stage.Id}' contains duplicate branch '{branch.Id}'.");
            }
            foreach (var stage in quest.Stages)
            {
                if (!string.IsNullOrWhiteSpace(stage.NextStageId) && !stageIds.Contains(stage.NextStageId)) throw new InvalidOperationException($"Quest '{quest.Id}' references missing stage '{stage.NextStageId}'.");
                foreach (var branch in stage.Branches) if (!string.IsNullOrWhiteSpace(branch.NextStageId) && !stageIds.Contains(branch.NextStageId)) throw new InvalidOperationException($"Quest '{quest.Id}' branch '{branch.Id}' references missing stage '{branch.NextStageId}'.");
                foreach (var choice in stage.Choices) if (!string.IsNullOrWhiteSpace(choice.NextStageId) && !stageIds.Contains(choice.NextStageId)) throw new InvalidOperationException($"Quest '{quest.Id}' choice '{choice.Id}' references missing stage '{choice.NextStageId}'.");
            }
        }
        foreach (var quest in quests)
            foreach (var prerequisite in quest.PrerequisiteQuestIds)
                if (!ids.Contains(prerequisite))
                    throw new InvalidOperationException($"Quest '{quest.Id}' references missing prerequisite quest '{prerequisite}'.");

        var visiting = new HashSet<string>(StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        foreach (var quest in quests)
            Visit(quest.Id);

        void Visit(string id)
        {
            if (visited.Contains(id)) return;
            if (!visiting.Add(id)) throw new InvalidOperationException($"Quest prerequisite cycle detected at '{id}'.");
            var quest = quests.First(q => q.Id == id);
            foreach (var prerequisite in quest.PrerequisiteQuestIds) Visit(prerequisite);
            visiting.Remove(id);
            visited.Add(id);
        }
    }

    private static void ValidateSaveKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("Quest save contains an empty key.");
    }

    private static void ValidateSavedState(QuestStateSaveData saved, Quest quest)
    {
        if (saved.CurrentStageIndex < -1 || saved.CurrentStageIndex >= quest.Stages.Count)
            throw new InvalidOperationException($"Quest '{saved.QuestId}' has an invalid stage index in save data.");
        if (saved.Status is QuestStateStatus.Active && saved.CurrentStageIndex < 0)
            throw new InvalidOperationException($"Active quest '{saved.QuestId}' has no current stage in save data.");
        if (saved.Status is not QuestStateStatus.Active && saved.CurrentStageIndex < -1)
            throw new InvalidOperationException($"Quest '{saved.QuestId}' has an invalid terminal stage index in save data.");
        if (saved.Status is (QuestStateStatus.Completed or QuestStateStatus.Failed or QuestStateStatus.Abandoned) && saved.CompletedAt is null)
            throw new InvalidOperationException($"Quest '{saved.QuestId}' terminal status requires a completion timestamp.");
        if (saved.StartedAt is null && saved.Status is not QuestStateStatus.Locked)
            throw new InvalidOperationException($"Quest '{saved.QuestId}' has no start timestamp for status '{saved.Status}'.");
        if (saved.CompletedAt is not null && saved.StartedAt is not null && saved.CompletedAt < saved.StartedAt)
            throw new InvalidOperationException($"Quest '{saved.QuestId}' has a completion timestamp before its start timestamp.");
        foreach (var pair in saved.Stages)
        {
            if (!int.TryParse(pair.Key, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var index) || index < 0 || index >= quest.Stages.Count)
                throw new InvalidOperationException($"Quest '{saved.QuestId}' has an invalid stage key '{pair.Key}'.");
            var objectiveIds = quest.Stages[index].Objectives.Select(o => o.Id).ToHashSet(StringComparer.Ordinal);
            foreach (var objectiveId in pair.Value.Progress.Keys)
                if (!objectiveIds.Contains(objectiveId)) throw new InvalidOperationException($"Quest '{saved.QuestId}' save contains unknown objective '{objectiveId}'.");
            foreach (var objectiveId in pair.Value.CompletedObjectives)
                if (!objectiveIds.Contains(objectiveId)) throw new InvalidOperationException($"Quest '{saved.QuestId}' save contains unknown completed objective '{objectiveId}'.");
            foreach (var progress in pair.Value.Progress)
            {
                if (progress.Value < 0) throw new InvalidOperationException($"Quest '{saved.QuestId}' save contains negative objective progress.");
                var max = quest.Stages[index].Objectives.First(o => o.Id == progress.Key).RequiredCount;
                if (progress.Value > max) throw new InvalidOperationException($"Quest '{saved.QuestId}' save contains progress above the objective limit.");
                var markedComplete = pair.Value.CompletedObjectives.Contains(progress.Key);
                if (markedComplete != (progress.Value >= max)) throw new InvalidOperationException($"Quest '{saved.QuestId}' save has inconsistent completion state for objective '{progress.Key}'.");
            }
            foreach (var completed in pair.Value.CompletedObjectives)
                if (!pair.Value.Progress.TryGetValue(completed, out var progress) || progress < quest.Stages[index].Objectives.First(o => o.Id == completed).RequiredCount)
                    throw new InvalidOperationException($"Quest '{saved.QuestId}' save marks objective '{completed}' complete without sufficient progress.");
        }
        if (saved.Status == QuestStateStatus.Active && !saved.Stages.ContainsKey(saved.CurrentStageIndex.ToString(System.Globalization.CultureInfo.InvariantCulture)))
            throw new InvalidOperationException($"Quest '{saved.QuestId}' active state is missing its current stage state.");
        foreach (var key in saved.Flags.Keys) ValidateSaveKey(key);
        foreach (var key in saved.Variables.Keys) ValidateSaveKey(key);
    }

    private sealed class ManagerEffectServices : IQuestEffectServices
    {
        private readonly IQuestEffectServices _inner; private readonly QuestManager _manager;
        public ManagerEffectServices(IQuestEffectServices inner, QuestManager manager) { _inner = inner; _manager = manager; }
        public bool TryGrantItem(string id, int q) => _inner.TryGrantItem(id, q);
        public bool TryTakeItem(string id, int q) => _inner.TryTakeItem(id, q);
        public void ModifyReputation(string id, float d) => _inner.ModifyReputation(id, d);
        public void UnlockArea(string id) => _inner.UnlockArea(id);
        public void EmitStoryEvent(string id) => _inner.EmitStoryEvent(id);
        public void SetGlobalFlag(string key, string value) => _manager.SetGlobalFlag(key, value);
        public void SetGlobalVariable(string key, QuestValue value) => _manager.SetGlobalVariable(key, value);
    }
}
