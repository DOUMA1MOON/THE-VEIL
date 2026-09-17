using Game.Quests.Persistence;

namespace Game.Quests.Core;

public sealed class QuestState
{
    private readonly Dictionary<string, QuestStageState> _stages = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _flags = new(StringComparer.Ordinal);
    private readonly Dictionary<string, QuestValue> _variables = new(StringComparer.Ordinal);

    public string QuestId { get; }
    public QuestStateStatus Status { get; private set; } = QuestStateStatus.Locked;
    public int CurrentStageIndex { get; private set; } = -1;
    public IReadOnlyDictionary<string, string> Flags => _flags;
    public IReadOnlyDictionary<string, QuestValue> Variables => _variables;
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public QuestState(string questId)
    {
        if (string.IsNullOrWhiteSpace(questId)) throw new ArgumentException("Quest id is required.", nameof(questId));
        QuestId = questId;
    }

    public void SetStatus(QuestStateStatus status) => Status = status;
    public void SetStage(int index)
    {
        if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
        CurrentStageIndex = index;
        _ = GetStageState(index);
    }
    public void Start(DateTimeOffset now)
    {
        Status = QuestStateStatus.Active;
        StartedAt = now;
        if (CurrentStageIndex < 0) CurrentStageIndex = 0;
        _ = GetCurrentStageState();
    }
    public void Complete(DateTimeOffset now) { Status = QuestStateStatus.Completed; CompletedAt = now; }
    public void Fail(DateTimeOffset now) { Status = QuestStateStatus.Failed; CompletedAt = now; }
    public void Abandon(DateTimeOffset now) { Status = QuestStateStatus.Abandoned; CompletedAt = now; }
    public QuestStageState GetCurrentStageState() => GetStageState(CurrentStageIndex);
    public QuestStageState GetStageState(int index)
    {
        if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
        var key = index.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (!_stages.TryGetValue(key, out var state))
        {
            state = new QuestStageState();
            _stages[key] = state;
        }
        return state;
    }
    public void SetFlag(string key, string value = "true") { ValidateKey(key); _flags[key] = value; }
    public bool HasFlag(string key) => _flags.ContainsKey(key);
    public bool TryGetFlag(string key, out string value) => _flags.TryGetValue(key, out value!);
    public void SetVariable(string key, QuestValue value) { ValidateKey(key); _variables[key] = value; }
    public bool TryGetVariable(string key, out QuestValue value) => _variables.TryGetValue(key, out value);

    internal QuestStateSaveData Capture() => new(
        QuestId, Status, CurrentStageIndex,
        _stages.ToDictionary(x => x.Key, x => x.Value.Capture(), StringComparer.Ordinal),
        new Dictionary<string, string>(_flags, StringComparer.Ordinal),
        new Dictionary<string, QuestValue>(_variables, StringComparer.Ordinal), StartedAt, CompletedAt);

    internal static QuestState Restore(QuestStateSaveData data)
    {
        var state = new QuestState(data.QuestId)
        {
            Status = data.Status,
            CurrentStageIndex = data.CurrentStageIndex,
            StartedAt = data.StartedAt,
            CompletedAt = data.CompletedAt
        };
        foreach (var flag in data.Flags) state._flags[flag.Key] = flag.Value;
        foreach (var variable in data.Variables) state._variables[variable.Key] = variable.Value;
        foreach (var stage in data.Stages) state._stages[stage.Key] = QuestStageState.Restore(stage.Value);
        return state;
    }

    private static void ValidateKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Key is required.", nameof(key));
    }
}

public readonly record struct QuestValue(QuestValueType Type, string Raw)
{
    public static QuestValue From(string value) => new(QuestValueType.String, value ?? throw new ArgumentNullException(nameof(value)));
    public static QuestValue From(int value) => new(QuestValueType.Integer, value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static QuestValue From(float value) => new(QuestValueType.Float, value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static QuestValue From(bool value) => new(QuestValueType.Boolean, value ? "true" : "false");
    public bool TryGetInt(out int value) => int.TryParse(Raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out value);
    public bool TryGetFloat(out float value) => float.TryParse(Raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out value);
    public bool TryGetBool(out bool value) => bool.TryParse(Raw, out value);
}

public sealed class QuestStageState
{
    private readonly Dictionary<string, int> _progress = new(StringComparer.Ordinal);
    private readonly HashSet<string> _completed = new(StringComparer.Ordinal);
    public IReadOnlyDictionary<string, int> Progress => _progress;
    public IReadOnlySet<string> CompletedObjectives => _completed;
    public int GetProgress(string id) => _progress.TryGetValue(id, out var value) ? value : 0;
    public void AddProgress(string id, int amount, int max)
    {
        if (amount <= 0) return;
        _progress[id] = (int)Math.Min((long)max, (long)GetProgress(id) + amount);
        if (_progress[id] >= max) _completed.Add(id);
    }
    public void SetProgress(string id, int value, int max)
    {
        _progress[id] = Math.Clamp(value, 0, max);
        if (_progress[id] >= max) _completed.Add(id);
        else _completed.Remove(id);
    }
    public bool IsComplete(string id) => _completed.Contains(id);
    internal QuestStageStateSaveData Capture() => new(new Dictionary<string, int>(_progress, StringComparer.Ordinal), _completed.ToHashSet(StringComparer.Ordinal));
    internal static QuestStageState Restore(QuestStageStateSaveData data)
    {
        var state = new QuestStageState();
        foreach (var item in data.Progress) state._progress[item.Key] = item.Value;
        foreach (var item in data.CompletedObjectives) state._completed.Add(item);
        return state;
    }
}
