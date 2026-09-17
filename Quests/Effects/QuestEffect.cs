using Game.Quests.Conditions;

namespace Game.Quests.Effects;

public abstract class QuestEffect
{
    public abstract void Apply(QuestEffectContext context);
}

public sealed class QuestEffectContext
{
    public QuestState State { get; }
    public IQuestEffectServices Services { get; }
    public QuestEffectContext(QuestState state, IQuestEffectServices services) { State = state; Services = services; }
}

public interface IQuestEffectServices
{
    bool TryGrantItem(string itemId, int quantity);
    bool TryTakeItem(string itemId, int quantity);
    void ModifyReputation(string npcId, float delta);
    void UnlockArea(string areaId);
    void EmitStoryEvent(string eventId);
    void SetGlobalFlag(string key, string value);
    void SetGlobalVariable(string key, QuestValue value);
}

public interface IQuestEffectTransaction : IDisposable
{
    void Commit();
    void Rollback();
}

/// Optional backend capability. When implemented, Quest Manager applies each effect group atomically.
public interface IQuestEffectTransactionServices
{
    IQuestEffectTransaction BeginTransaction();
}

public sealed class SetFlagEffect : QuestEffect
{
    private readonly string _key, _value;
    private readonly bool _global;
    public SetFlagEffect(string key, string value = "true", bool global = false) { _key = key; _value = value; _global = global; }
    public override void Apply(QuestEffectContext c) { if (_global) c.Services.SetGlobalFlag(_key, _value); else c.State.SetFlag(_key, _value); }
}

public sealed class SetVariableEffect : QuestEffect
{
    private readonly string _key;
    private readonly QuestValue _value;
    private readonly bool _global;
    public SetVariableEffect(string key, QuestValue value, bool global = false) { _key = key; _value = value; _global = global; }
    public override void Apply(QuestEffectContext c) { if (_global) c.Services.SetGlobalVariable(_key, _value); else c.State.SetVariable(_key, _value); }
}

public sealed class GrantItemEffect : QuestEffect
{
    private readonly string _id; private readonly int _qty;
    public GrantItemEffect(string id, int qty = 1) { if (qty < 1) throw new ArgumentOutOfRangeException(nameof(qty)); _id = id; _qty = qty; }
    public override void Apply(QuestEffectContext c) { if (!c.Services.TryGrantItem(_id, _qty)) throw new InvalidOperationException($"Quest reward could not grant item '{_id}'."); }
}
public sealed class TakeItemEffect : QuestEffect
{
    private readonly string _id; private readonly int _qty;
    public TakeItemEffect(string id, int qty = 1) { if (qty < 1) throw new ArgumentOutOfRangeException(nameof(qty)); _id = id; _qty = qty; }
    public override void Apply(QuestEffectContext c) { if (!c.Services.TryTakeItem(_id, _qty)) throw new InvalidOperationException($"Quest effect could not take item '{_id}'."); }
}
public sealed class ModifyReputationEffect : QuestEffect
{
    private readonly string _npc; private readonly float _delta;
    public ModifyReputationEffect(string npc, float delta) { _npc = npc; _delta = delta; }
    public override void Apply(QuestEffectContext c) => c.Services.ModifyReputation(_npc, _delta);
}
public sealed class UnlockAreaEffect : QuestEffect
{
    private readonly string _id; public UnlockAreaEffect(string id) => _id = id;
    public override void Apply(QuestEffectContext c) => c.Services.UnlockArea(_id);
}
public sealed class EmitStoryEventEffect : QuestEffect
{
    private readonly string _id; public EmitStoryEventEffect(string id) => _id = id;
    public override void Apply(QuestEffectContext c) => c.Services.EmitStoryEvent(_id);
}
public sealed record QuestReward
{
    public string Id { get; }
    public IReadOnlyList<QuestEffect> Effects { get; }
    public QuestReward(string id, IReadOnlyList<QuestEffect> effects)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Reward id is required.", nameof(id));
        Id = id;
        Effects = effects ?? throw new ArgumentNullException(nameof(effects));
    }
}
