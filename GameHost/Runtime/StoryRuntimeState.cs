namespace GameHost.Runtime;

/// <summary>Host-side persistent progression bridge for the playable Story Mode.</summary>
public sealed class StoryRuntimeState
{
    private readonly HashSet<string> _flags = new(StringComparer.Ordinal);
    public int Chapter { get; private set; } = 1;
    public int QuestProgress { get; private set; }
    public IReadOnlyCollection<string> Flags => _flags;
    public string Objective { get; private set; } = "Investigate the target site";

    public void Reset()
    {
        Chapter = 1; QuestProgress = 0; Objective = "Investigate the target site"; _flags.Clear();
        _flags.Add("story.toa_nexus.origin.trace_found");
    }
    public void Restore(int chapter, IEnumerable<string>? flags, int questProgress, string? objective)
    {
        Chapter = Math.Clamp(chapter, 1, 10); QuestProgress = Math.Clamp(questProgress, 0, 100); Objective = string.IsNullOrWhiteSpace(objective) ? "Investigate the target site" : objective;
        _flags.Clear(); foreach (var f in flags ?? Array.Empty<string>()) if (!string.IsNullOrWhiteSpace(f)) _flags.Add(f);
    }
    public void Handle(string action)
    {
        switch (action)
        {
            case "interact":
                QuestProgress = Math.Max(QuestProgress, 20); _flags.Add("story.toa_nexus.origin.trace_found"); Objective = "Investigate the target site and continue toward the Nexus sector"; break;
            case "combat_defeated":
                QuestProgress = Math.Max(QuestProgress, 80); Chapter = Math.Max(Chapter, 2); _flags.Add("story.toa_nexus.nexus_v01.discovered"); _flags.Add("story.target.defeated"); Objective = "Review combat evidence and continue toward the Nexus sector"; break;
            case "nexus":
                Chapter = Math.Max(Chapter, 3); QuestProgress = Math.Max(QuestProgress, 90); _flags.Add("story.toa_nexus.nexus.identity_confirmed"); Objective = "Follow the evidence and uncover the Corporation"; break;
            case "toa_reveal":
                Chapter = Math.Max(Chapter, 8); QuestProgress = Math.Max(QuestProgress, 95); _flags.Add("story.toa_nexus.toa_control_origin.known"); _flags.Add("story.toa_nexus.friendship.known"); Objective = "Understand the truth behind the Veil"; break;
        }
    }
}
