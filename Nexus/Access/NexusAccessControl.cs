namespace Game.Nexus.Access;
using Game.Nexus.Core;
public sealed record NexusAccessRule(string ResourceId, NexusAccessLevel RequiredLevel, bool ToaOnly=false);
public sealed class NexusAccessControl
{
    private readonly Dictionary<string,NexusAccessRule> _rules=new(StringComparer.Ordinal);
    public void Upsert(NexusAccessRule rule){if(rule is null||string.IsNullOrWhiteSpace(rule.ResourceId))throw new ArgumentException("Resource id required.",nameof(rule));_rules[rule.ResourceId]=rule;}
    public bool CanAccess(string resourceId,NexusAccessLevel level,bool isToa)=>_rules.TryGetValue(resourceId,out var r)&&level>=r.RequiredLevel&&(!r.ToaOnly||isToa);
    public bool TryGet(string resourceId,out NexusAccessRule rule)=>_rules.TryGetValue(resourceId,out rule!);
    public IReadOnlyList<NexusAccessRule> CaptureRules()=>_rules.Values.Select(r=>r with { }).ToList();
    public IReadOnlyDictionary<string,NexusAccessLevel> CaptureLevels()=>_rules.ToDictionary(x=>x.Key,x=>x.Value.RequiredLevel,StringComparer.Ordinal);
    public void RestoreRules(IEnumerable<NexusAccessRule> rules){if(rules is null)throw new ArgumentNullException(nameof(rules));_rules.Clear();foreach(var r in rules)Upsert(r);}
}
