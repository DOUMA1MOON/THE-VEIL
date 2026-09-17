namespace Game.Dialogue.Knowledge;

public interface IKnowledgeStore
{
    IReadOnlyList<KnowledgeRecord> Records { get; }
    bool Has(string knowledgeId);
    bool HasSubject(string subjectId);
    bool TryGet(string knowledgeId, out KnowledgeRecord record);
    void Learn(KnowledgeRecord record);
    void Forget(string knowledgeId);
    IReadOnlyList<KnowledgeRecord> FindBySubject(string subjectId);
}