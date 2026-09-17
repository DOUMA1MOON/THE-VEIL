using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
namespace Game.Inventory.Items;

public sealed class ItemInstance
{
    public string InstanceId { get; }
    public ItemDefinition Definition { get; }
    public int Quantity { get; private set; }
    public float Durability { get; private set; }
    public ItemCondition Condition { get; private set; }
    public IReadOnlyDictionary<string,string> CustomData => _customDataView;
    private readonly Dictionary<string,string> _customData;
    private readonly ReadOnlyDictionary<string,string> _customDataView;

    public ItemInstance(string instanceId, ItemDefinition definition, int quantity = 1, float? durability = null, ItemCondition condition = ItemCondition.New, IReadOnlyDictionary<string,string>? customData = null)
    {
        if (string.IsNullOrWhiteSpace(instanceId)) throw new ArgumentException("Instance ID is required.", nameof(instanceId));
        InstanceId = instanceId.Trim();
        Definition = definition ?? throw new ArgumentNullException(nameof(definition));
        var maxQuantity = definition.Stackable ? definition.MaxStack : 1;
        if (quantity < 1 || quantity > maxQuantity) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (definition.HasDurability)
        {
            var value = durability ?? definition.MaxDurability;
            if (float.IsNaN(value) || float.IsInfinity(value) || value < 0 || value > definition.MaxDurability) throw new ArgumentOutOfRangeException(nameof(durability));
            var expected = ConditionFor(value, definition.MaxDurability);
            if (condition != expected) throw new ArgumentException("Condition does not match durability.", nameof(condition));
            Durability = value; Condition = condition;
        }
        else
        {
            if (durability.HasValue && MathF.Abs(durability.Value) > 0.0001f) throw new ArgumentOutOfRangeException(nameof(durability));
            if (condition != ItemCondition.New) throw new ArgumentException("Non-durable items must have New condition.", nameof(condition));
            Durability = 0; Condition = ItemCondition.New;
        }
        Quantity = quantity;
        _customData = customData is null ? new() : new(customData);
        _customDataView = new ReadOnlyDictionary<string,string>(_customData);
    }

    internal bool TrySetQuantity(int value) { if (value < 1 || value > (Definition.Stackable ? Definition.MaxStack : 1)) return false; Quantity = value; return true; }
    internal bool TryChangeQuantity(int delta)
    {
        var next=(long)Quantity+delta;
        if(next<1||next>(Definition.Stackable?Definition.MaxStack:1))return false;
        Quantity=(int)next;return true;
    }
    internal bool TrySetDurability(float value)
    {
        if (!Definition.HasDurability || float.IsNaN(value) || float.IsInfinity(value) || value < 0 || value > Definition.MaxDurability) return false;
        Durability = value; Condition = ConditionFor(Durability, Definition.MaxDurability); return true;
    }
    public ItemInstance Clone(string newInstanceId, int quantity) => new(newInstanceId, Definition, quantity, Durability, Condition, _customData);
    internal ItemInstance CloneExact() => new(InstanceId, Definition, Quantity, Durability, Condition, _customData);
    private static ItemCondition ConditionFor(float durability,float max) => durability <= 0 ? ItemCondition.Broken : durability < max * .25f ? ItemCondition.Damaged : durability < max * .75f ? ItemCondition.Used : durability >= max * .99f ? ItemCondition.New : ItemCondition.Good;
}
