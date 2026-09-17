using System;
using System.Collections.Generic;

namespace Game.NPC.AI;

public enum NPCPerceptionSense { Sight, Hearing, Threat, Interaction, WorldEvent }

public sealed record NPCPerceptionStimulus(
    string SourceId,
    NPCPerceptionSense Sense,
    float Strength,
    float Distance,
    DateTimeOffset Timestamp,
    bool IsHostile = false,
    string? EventId = null);

public sealed class NPCPerception
{
    private readonly Dictionary<string, NPCPerceptionStimulus> _stimuli = new(StringComparer.Ordinal);
    public IReadOnlyCollection<NPCPerceptionStimulus> Stimuli => _stimuli.Values;

    public void Observe(NPCPerceptionStimulus stimulus)
    {
        if (stimulus is null || string.IsNullOrWhiteSpace(stimulus.SourceId)) return;
        _stimuli[stimulus.SourceId] = stimulus;
    }

    public void Forget(string sourceId) => _stimuli.Remove(sourceId);
    public bool CanPerceive(string sourceId) => _stimuli.ContainsKey(sourceId);

    public bool HasThreat(out NPCPerceptionStimulus? stimulus)
    {
        foreach (var item in _stimuli.Values)
        {
            if (item.IsHostile || item.Sense == NPCPerceptionSense.Threat)
            {
                stimulus = item;
                return true;
            }
        }
        stimulus = null;
        return false;
    }

    public void Expire(DateTimeOffset now, TimeSpan lifetime)
    {
        var expired = new List<string>();
        foreach (var item in _stimuli)
            if (now - item.Value.Timestamp > lifetime) expired.Add(item.Key);
        foreach (var id in expired) _stimuli.Remove(id);
    }
}
