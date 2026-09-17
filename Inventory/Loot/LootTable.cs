namespace Game.Inventory.Loot;
public sealed class LootTable
{
    public string LootTableId{get;} public IReadOnlyList<LootEntry> Entries{get;} public LootTable(string id,IReadOnlyList<LootEntry> entries){if(string.IsNullOrWhiteSpace(id))throw new ArgumentException("Loot table ID is required.",nameof(id));LootTableId=id;Entries=entries??throw new ArgumentNullException(nameof(entries));}
}
