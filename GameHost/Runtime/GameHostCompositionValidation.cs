namespace GameHost.Runtime;

public static class GameHostCompositionValidation
{
    public static IReadOnlyList<string> Validate(GameHostComposition composition)
    {
        ArgumentNullException.ThrowIfNull(composition);
        var errors = new List<string>();
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var adapter in composition.Adapters)
        {
            if (adapter is null) { errors.Add("Null adapter"); continue; }
            if (string.IsNullOrWhiteSpace(adapter.Name)) errors.Add("Adapter name is blank");
            else if (!names.Add(adapter.Name)) errors.Add($"Duplicate adapter: {adapter.Name}");
        }
        var required = new[] { "World", "Characters", "NPC", "Combat", "Inventory", "Quests", "Dialogue", "Nexus", "Audio", "SaveSystem", "Settings", "Story", "UI", "ThreeD" };
        foreach (var name in required)
            if (!names.Contains(name)) errors.Add($"Missing adapter: {name}");
        return errors;
    }
}
