namespace Game.Inventory.Loot;
public sealed class LootGenerator
{
    private readonly Random _random; public LootGenerator(Random? random=null)=>_random=random??Random.Shared;
    public IReadOnlyList<LootEntry> Select(LootTable table){var result=new List<LootEntry>();foreach(var e in table.Entries)if(e.Guaranteed||_random.NextDouble()<Math.Clamp(e.Weight,0,1))result.Add(e);return result;}
}
