using Game.Quests.Integrations;

namespace Game.Quests.Conditions;

public abstract class QuestCondition
{
    public abstract bool Evaluate(QuestEvaluationContext context);
}
public sealed class QuestEvaluationContext
{
    public QuestStateAccessor State { get; }
    public IQuestInventory? Inventory { get; }
    public IQuestNpcService? Npcs { get; }
    public IQuestWorldService? World { get; }
    public IQuestCharacterService? Character { get; }
    public IQuestReputationService? Reputation { get; }
    public QuestEvaluationContext(QuestStateAccessor state,IQuestInventory? inventory=null,IQuestNpcService? npcs=null,IQuestWorldService? world=null,IQuestCharacterService? character=null,IQuestReputationService? reputation=null)
    {State=state;Inventory=inventory;Npcs=npcs;World=world;Character=character;Reputation=reputation;}
}
public sealed class QuestStateAccessor
{
    private readonly Func<string,bool> _completed;
    private readonly Func<string,bool> _active;
    private readonly Func<string,bool> _flag;
    private readonly Func<string,QuestValue?> _variable;
    public QuestStateAccessor(Func<string,bool> completed,Func<string,bool> active,Func<string,bool> flag,Func<string,QuestValue?> variable){_completed=completed;_active=active;_flag=flag;_variable=variable;}
    public bool IsQuestCompleted(string id)=>_completed(id);
    public bool IsQuestActive(string id)=>_active(id);
    public bool HasFlag(string key)=>_flag(key);
    public bool TryGetVariable(string key,out QuestValue value){var v=_variable(key);if(v.HasValue){value=v.Value;return true;}value=default;return false;}
}
public sealed class CompletedQuestCondition : QuestCondition { private readonly string _id; public CompletedQuestCondition(string id)=>_id=id; public override bool Evaluate(QuestEvaluationContext c)=>c.State.IsQuestCompleted(_id); }
public sealed class ActiveQuestCondition : QuestCondition { private readonly string _id; public ActiveQuestCondition(string id)=>_id=id; public override bool Evaluate(QuestEvaluationContext c)=>c.State.IsQuestActive(_id); }
public sealed class FlagCondition : QuestCondition { private readonly string _key; private readonly bool _expected; public FlagCondition(string key,bool expected=true){_key=key;_expected=expected;} public override bool Evaluate(QuestEvaluationContext c)=>c.State.HasFlag(_key)==_expected; }
public sealed class VariableCondition : QuestCondition
{
    private readonly string _key; private readonly ComparisonOperator _op; private readonly QuestValue _expected;
    public VariableCondition(string key,ComparisonOperator op,QuestValue expected){_key=key;_op=op;_expected=expected;}
    public override bool Evaluate(QuestEvaluationContext c)
    {
        if(!c.State.TryGetVariable(_key,out var actual))return false;
        if(actual.Type!=_expected.Type)return false;
        int cmp = actual.Type switch
        {
            QuestValueType.Integer => CompareInt(actual, _expected),
            QuestValueType.Float => CompareFloat(actual, _expected),
            QuestValueType.Boolean => CompareBool(actual, _expected),
            _ => string.CompareOrdinal(actual.Raw, _expected.Raw)
        };
        return _op switch {ComparisonOperator.Equal=>cmp==0,ComparisonOperator.NotEqual=>cmp!=0,ComparisonOperator.Greater=>cmp>0,ComparisonOperator.GreaterOrEqual=>cmp>=0,ComparisonOperator.Less=>cmp<0,ComparisonOperator.LessOrEqual=>cmp<=0,_=>false};
    }
    private static int CompareInt(QuestValue a,QuestValue b){a.TryGetInt(out var x);b.TryGetInt(out var y);return x.CompareTo(y);}
    private static int CompareFloat(QuestValue a, QuestValue b) { a.TryGetFloat(out var x); b.TryGetFloat(out var y); return x.CompareTo(y); }
    private static int CompareBool(QuestValue a, QuestValue b)
    {
        if (!a.TryGetBool(out var x) || !b.TryGetBool(out var y)) return string.CompareOrdinal(a.Raw, b.Raw);
        return x.CompareTo(y);
    }
}
public sealed class InventoryItemCondition : QuestCondition
{
    private readonly string _item; private readonly int _qty;
    public InventoryItemCondition(string item,int quantity=1){_item=item;_qty=quantity;}
    public override bool Evaluate(QuestEvaluationContext c)=>c.Inventory?.HasItem(_item,_qty)==true;
}
public sealed class InventoryInstanceCondition : QuestCondition
{
    private readonly string _instance;
    public InventoryInstanceCondition(string instance)=>_instance=instance;
    public override bool Evaluate(QuestEvaluationContext c)=>c.Inventory?.HasInstance(_instance)==true;
}
public sealed class NpcAliveCondition : QuestCondition
{
    private readonly string _npc;
    public NpcAliveCondition(string npc)=>_npc=npc;
    public override bool Evaluate(QuestEvaluationContext c)=>c.Npcs?.IsAlive(_npc)==true;
}
public sealed class NpcRelationCondition : QuestCondition
{
    private readonly string _npc; private readonly float _min;
    public NpcRelationCondition(string npc,float minReputation){_npc=npc;_min=minReputation;}
    public override bool Evaluate(QuestEvaluationContext c)=>c.Npcs?.GetReputation(_npc)>=_min;
}
public sealed class WorldAvailableCondition : QuestCondition
{
    private readonly string _id;
    public WorldAvailableCondition(string worldObjectId)=>_id=worldObjectId;
    public override bool Evaluate(QuestEvaluationContext c)=>c.World?.IsAvailable(_id)==true;
}
public sealed class AreaUnlockedCondition : QuestCondition
{
    private readonly string _id;
    public AreaUnlockedCondition(string areaId)=>_id=areaId;
    public override bool Evaluate(QuestEvaluationContext c)=>c.World?.IsAreaUnlocked(_id)==true;
}
public sealed class PlayerAtLocationCondition : QuestCondition
{
    private readonly string _location;
    public PlayerAtLocationCondition(string locationId)=>_location=locationId;
    public override bool Evaluate(QuestEvaluationContext c)=>c.Character?.IsAtLocation(_location)==true;
}
