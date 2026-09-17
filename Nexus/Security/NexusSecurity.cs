namespace Game.Nexus.Security;
using Game.Nexus.Core;
public sealed record NexusSecurityRule(string Id, string ResourceId, NexusAccessLevel MinimumLevel, bool DenyWithoutToa=false);
public sealed class NexusSecurityPolicy
{
    private readonly Dictionary<string,NexusSecurityRule> _rules=new(StringComparer.Ordinal);
    public void Register(NexusSecurityRule rule){if(string.IsNullOrWhiteSpace(rule.Id))throw new ArgumentException("Rule id required.");_rules[rule.Id]=rule;}
    public bool IsAllowed(string resourceId,NexusAccessLevel level,bool isToa)
    {
        var matches=_rules.Values.Where(x=>x.ResourceId==resourceId).ToList();
        if(matches.Count==0)return true;
        return matches.All(x=>level>=x.MinimumLevel && (!x.DenyWithoutToa||isToa));
    }
}
