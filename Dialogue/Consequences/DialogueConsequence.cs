using Game.Dialogue.Services;

namespace Game.Dialogue.Consequences;

public abstract class DialogueConsequence
{
    public abstract void Apply(DialogueExecutionContext context);
}

public sealed class LearnKnowledgeConsequence : DialogueConsequence
{
    private readonly Knowledge.KnowledgeRecord _record;
    public LearnKnowledgeConsequence(Knowledge.KnowledgeRecord record) => _record = record;
    public override void Apply(DialogueExecutionContext context) => context.PlayerKnowledge.Learn(_record);
}

public sealed class ForgetKnowledgeConsequence : DialogueConsequence
{
    private readonly string _id;
    public ForgetKnowledgeConsequence(string id) => _id = id;
    public override void Apply(DialogueExecutionContext context) => context.PlayerKnowledge.Forget(_id);
}

public sealed class ModifyRelationshipConsequence : DialogueConsequence
{
    private readonly string _npc; private readonly float _trust, _respect, _fear, _friendship, _hostility, _reputation;
    public ModifyRelationshipConsequence(string npc, float trust = 0, float respect = 0, float fear = 0, float friendship = 0, float hostility = 0, float reputation = 0)
    { _npc = npc; _trust = trust; _respect = respect; _fear = fear; _friendship = friendship; _hostility = hostility; _reputation = reputation; }
    public override void Apply(DialogueExecutionContext context)
    {
        var npc = context.NpcResolver?.Invoke(_npc) ?? throw new InvalidOperationException($"NPC '{_npc}' was not resolved.");
        npc.PlayerRelationship.Modify(_trust, _respect, _fear, _friendship, _hostility, _reputation);
    }
}

public sealed class RememberConsequence : DialogueConsequence
{
    private readonly string _eventId, _source, _result, _subject; private readonly int _importance;
    public RememberConsequence(string eventId, string source, string result, int importance = 50, string subject = "", string? category = null)
    { _eventId = eventId; _source = source; _result = result; _importance = importance; _subject = subject; Category = category; }
    public string? Category { get; }
    public override void Apply(DialogueExecutionContext context)
    {
        var npc = context.NpcResolver?.Invoke(context.PrimaryNpcId);
        npc?.Memory.Remember(new Game.NPC.Relations.NPCMemoryEvent(_eventId, DateTimeOffset.UtcNow, _importance, _source, _result, string.IsNullOrWhiteSpace(_subject) ? null : _subject, Category));
    }
}

public sealed class InventoryGiveConsequence : DialogueConsequence
{
    private readonly string _id; private readonly int _qty;
    public InventoryGiveConsequence(string id, int quantity = 1) { _id = id; _qty = quantity; }
    public override void Apply(DialogueExecutionContext context)
    {
        if (context.Inventory?.TryGrant(_id, _qty) != true) throw new InvalidOperationException($"Could not grant item '{_id}'.");
    }
}

public sealed class InventoryTakeConsequence : DialogueConsequence
{
    private readonly string _id; private readonly int _qty;
    public InventoryTakeConsequence(string id, int quantity = 1) { _id = id; _qty = quantity; }
    public override void Apply(DialogueExecutionContext context)
    {
        if (context.Inventory?.TryTake(_id, _qty) != true) throw new InvalidOperationException($"Could not take item '{_id}'.");
    }
}

public sealed class StartQuestConsequence : DialogueConsequence
{
    private readonly string _questId;
    public StartQuestConsequence(string questId) => _questId = questId;
    public override void Apply(DialogueExecutionContext context)
    {
        if (context.Quests?.StartQuest(_questId) != true) throw new InvalidOperationException($"Quest '{_questId}' could not be started.");
    }
}

public sealed class QuestEventConsequence : DialogueConsequence
{
    private readonly Quests.Events.QuestEvent _event;
    public QuestEventConsequence(Quests.Events.QuestEvent @event) => _event = @event;
    public override void Apply(DialogueExecutionContext context) => context.Quests?.HandleEvent(_event);
}

public sealed class SetWorldFlagConsequence : DialogueConsequence
{
    private readonly string _key; private readonly bool _value;
    public SetWorldFlagConsequence(string key, bool value = true) { _key = key; _value = value; }
    public override void Apply(DialogueExecutionContext context) => context.World?.SetFlag(_key, _value);
}

public sealed class EmitDialogueEventConsequence : DialogueConsequence
{
    private readonly string _eventId;
    public EmitDialogueEventConsequence(string eventId) => _eventId = eventId;
    public override void Apply(DialogueExecutionContext context) => context.Events.EmitCustom(_eventId, context.PrimaryNpcId);
}