using Game.Quests.Core;

namespace Game.Quests.Repository;

public interface IQuestRepository
{
    bool TryGet(string questId,out Quest quest);
    IReadOnlyList<Quest> GetAll();
}
public sealed class InMemoryQuestRepository : IQuestRepository
{
    private readonly Dictionary<string,Quest> _quests=new(StringComparer.Ordinal);
    public void Add(Quest quest){if(quest is null)throw new ArgumentNullException(nameof(quest));if(!_quests.TryAdd(quest.Id,quest))throw new InvalidOperationException($"Quest '{quest.Id}' already exists.");}
    public bool TryGet(string id,out Quest quest)=>_quests.TryGetValue(id,out quest!);
    public IReadOnlyList<Quest> GetAll()=>_quests.Values.ToList();
}
