using Game.Dialogue.Core;

namespace Game.Dialogue.Knowledge;

public sealed record KnowledgeRecord(
    string Id,
    KnowledgeType Type,
    string SubjectId,
    KnowledgeTruthStatus TruthStatus,
    string SourceId,
    float Confidence = 1f,
    DateTimeOffset? LearnedAt = null,
    string? RelatedEventId = null,
    string? EvidenceId = null)
{
    public DateTimeOffset EffectiveLearnedAt => LearnedAt ?? DateTimeOffset.UtcNow;
}