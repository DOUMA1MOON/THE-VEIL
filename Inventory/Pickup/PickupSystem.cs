using Game.Characters.Interfaces;
using Game.Inventory.Items;
using Game.Inventory.Interfaces;

namespace Game.Inventory.Pickup;

public interface IPickupLifecycle { void OnPickedUp(string pickupId, string characterId); }

public sealed class PickupSystem : IInteractable
{
    private readonly IInventory _inventory; private readonly Func<string,ItemDefinition?> _definitions; private readonly PickupData _data; private readonly IPickupLifecycle? _lifecycle; private bool _consumed;
    public string InteractionId => $"pickup:{_data.PickupId}";
    public PickupSystem(IInventory inventory, PickupData data, Func<string,ItemDefinition?> definitions, IPickupLifecycle? lifecycle=null) { _inventory=inventory??throw new ArgumentNullException(nameof(inventory)); _data=data??throw new ArgumentNullException(nameof(data)); _definitions=definitions??throw new ArgumentNullException(nameof(definitions)); _lifecycle=lifecycle; }
    public bool CanInteract(ICharacterInteractionContext context){var d=_definitions(_data.ItemId);return !_consumed&&context.IsCharacterAvailable&&!string.IsNullOrWhiteSpace(context.CharacterId)&&d is not null&&_inventory.CanAdd(d,_data.Quantity);}
    public void Interact(ICharacterInteractionContext context)
    {
        if(_consumed||context is null)return;
        var d=_definitions(_data.ItemId);
        if(!context.IsCharacterAvailable||string.IsNullOrWhiteSpace(context.CharacterId)||d is null||!_inventory.CanAdd(d,_data.Quantity))return;
        if(!_inventory.AddQuantity(d,_data.Quantity,out var added)||added!=_data.Quantity)return;
        _consumed=true;
        try { _lifecycle?.OnPickedUp(_data.PickupId,context.CharacterId); } catch { /* Pickup lifecycle is a post-commit notification; World remains authoritative. */ }
    }
}
