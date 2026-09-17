using Game.Dialogue.Services;

namespace Game.Dialogue.Conditions;

public abstract class DialogueCondition
{
    public abstract bool Evaluate(DialogueEvaluationContext context);
}

public sealed class DialogueEvaluationContext
{
    public DialogueRuntimeContext Runtime { get; }
    public DialogueEvaluationContext(DialogueRuntimeContext runtime) => Runtime = runtime;
}

public sealed class KnowledgeCondition : DialogueCondition
{
    private readonly string _id;
    public KnowledgeCondition(string id) => _id = id;
    public override bool Evaluate(DialogueEvaluationContext c) => c.Runtime.PlayerKnowledge.Has(_id);
}

public sealed class KnowledgeTruthCondition : DialogueCondition
{
    private readonly string _id;
    private readonly Game.Dialogue.Core.KnowledgeTruthStatus _status;
    public KnowledgeTruthCondition(string id, Game.Dialogue.Core.KnowledgeTruthStatus status) { _id = id; _status = status; }
    public override bool Evaluate(DialogueEvaluationContext c) =>
        c.Runtime.PlayerKnowledge.TryGet(_id, out var x) && x.TruthStatus == _status;
}

public sealed class ItemCondition : DialogueCondition
{
    private readonly string _id; private readonly int _quantity;
    public ItemCondition(string id, int quantity = 1) { _id = id; _quantity = quantity; }
    public override bool Evaluate(DialogueEvaluationContext c) => c.Runtime.Inventory?.HasItem(_id, _quantity) == true;
}

public sealed class QuestCompletedCondition : DialogueCondition
{
    private readonly string _id;
    public QuestCompletedCondition(string id) => _id = id;
    public override bool Evaluate(DialogueEvaluationContext c) => c.Runtime.Quests?.CompletedQuestIds.Contains(_id) == true;
}

public sealed class QuestActiveCondition : DialogueCondition
{
    private readonly string _id;
    public QuestActiveCondition(string id) => _id = id;
    public override bool Evaluate(DialogueEvaluationContext c) => c.Runtime.Quests?.ActiveQuestIds.Contains(_id) == true;
}

public sealed class RelationshipCondition : DialogueCondition
{
    private readonly float? _trust; private readonly float? _friendship; private readonly float? _hostility;
    public RelationshipCondition(float? trust = null, float? friendship = null, float? hostility = null)
    { _trust = trust; _friendship = friendship; _hostility = hostility; }
    public override bool Evaluate(DialogueEvaluationContext c)
    {
        var r = c.Runtime.NpcResolver?.Invoke(c.Runtime.PrimaryNpcId)?.PlayerRelationship;
        return r is not null
            && (!_trust.HasValue || r.Trust >= _trust.Value)
            && (!_friendship.HasValue || r.Friendship >= _friendship.Value)
            && (!_hostility.HasValue || r.Hostility >= _hostility.Value);
    }
}

public sealed class ReputationCondition : DialogueCondition
{
    private readonly string _key; private readonly float _min;
    public ReputationCondition(string key, float minimum) { _key = key; _min = minimum; }
    public override bool Evaluate(DialogueEvaluationContext c) => (c.Runtime.Reputation?.Get(_key) ?? float.MinValue) >= _min;
}

public sealed class LocationCondition : DialogueCondition
{
    private readonly string _id;
    public LocationCondition(string id) => _id = id;
    public override bool Evaluate(DialogueEvaluationContext c) => c.Runtime.World?.IsLocation(_id) == true;
}

public sealed class WorldFlagCondition : DialogueCondition
{
    private readonly string _id; private readonly bool _expected;
    public WorldFlagCondition(string id, bool expected = true) { _id = id; _expected = expected; }
    public override bool Evaluate(DialogueEvaluationContext c) => (c.Runtime.World?.HasFlag(_id) ?? false) == _expected;
}

public sealed class CombatEventCondition : DialogueCondition
{
    private readonly string _eventId;
    public CombatEventCondition(string eventId) => _eventId = eventId;
    public override bool Evaluate(DialogueEvaluationContext c) => c.Runtime.Combat?.HasEvent(_eventId) == true;
}

public sealed class TimeCondition : DialogueCondition
{
    private readonly int _start; private readonly int _end;
    public TimeCondition(int startMinute, int endMinute) { _start = startMinute; _end = endMinute; }
    public override bool Evaluate(DialogueEvaluationContext c) => c.Runtime.Time?.IsInRange(_start, _end) == true;
}

public sealed class AllCondition : DialogueCondition
{
    private readonly IReadOnlyList<DialogueCondition> _conditions;
    public AllCondition(IEnumerable<DialogueCondition> conditions) => _conditions = conditions.ToList();
    public override bool Evaluate(DialogueEvaluationContext c) => _conditions.All(x => x.Evaluate(c));
}

public sealed class AnyCondition : DialogueCondition
{
    private readonly IReadOnlyList<DialogueCondition> _conditions;
    public AnyCondition(IEnumerable<DialogueCondition> conditions) => _conditions = conditions.ToList();
    public override bool Evaluate(DialogueEvaluationContext c) => _conditions.Any(x => x.Evaluate(c));
}

public sealed class NotCondition : DialogueCondition
{
    private readonly DialogueCondition _inner;
    public NotCondition(DialogueCondition inner) => _inner = inner;
    public override bool Evaluate(DialogueEvaluationContext c) => !_inner.Evaluate(c);
}