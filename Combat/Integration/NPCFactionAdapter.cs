using System;
using Game.Combat.Interfaces;
using Game.NPC.Interfaces;

namespace Game.Combat.Integration;

public sealed class NPCFactionAdapter : ICombatFactionProvider, ICombatAreaRuleProvider
{
    private readonly INPCFactionProvider _provider;
    public NPCFactionAdapter(INPCFactionProvider provider) => _provider = provider ?? throw new ArgumentNullException(nameof(provider));
    public string? GetFactionId(string entityId) => _provider.GetFactionId(entityId);
    public float GetRelation(string entityId, string otherFactionId) => _provider.GetFactionRelation(entityId, otherFactionId);
    public bool IsFriendly(string sourceId, string targetId) => GetFactionId(sourceId) is { } source && GetFactionId(targetId) is { } target && source == target;
    public bool IsHostile(string sourceId, string targetId) => GetFactionId(sourceId) is { } source && GetFactionId(targetId) is { } target && GetRelation(sourceId, target) < -0.5f;
    public bool IsCombatAllowed(string entityId, string? regionId, string? locationId)
    {
        if (!string.IsNullOrWhiteSpace(locationId) && !_provider.IsAllowedInArea(entityId, locationId!)) return false;
        if (!string.IsNullOrWhiteSpace(regionId) && !_provider.IsAllowedInArea(entityId, regionId!)) return false;
        return true;
    }
}
