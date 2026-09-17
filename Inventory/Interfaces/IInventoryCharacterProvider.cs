namespace Game.Inventory.Interfaces;
public interface IInventoryCharacterProvider { string CharacterId { get; } bool IsAvailable { get; } bool TryRestoreHealth(float amount); }
public interface IInventoryStaminaProvider { bool TryRestoreStamina(float amount); }
