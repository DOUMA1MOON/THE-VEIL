namespace Game.Inventory.Consumables;
public sealed record ConsumableData(string ItemId,float HealthRestore=0f,float StaminaRestore=0f,bool RemoveOnUse=true);
