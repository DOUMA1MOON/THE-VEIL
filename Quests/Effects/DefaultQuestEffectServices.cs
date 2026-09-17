using Game.Quests.Core;
using Game.Quests.Integrations;

namespace Game.Quests.Effects;

public sealed class DefaultQuestEffectServices : IQuestEffectServices
{
    private readonly IQuestInventory? _inventory;
    private readonly IQuestReputationService? _reputation;
    private readonly Action<string>? _unlockArea;
    private readonly Action<string>? _storyEvent;
    private readonly Action<string, string>? _globalFlag;
    private readonly Action<string, QuestValue>? _globalVariable;

    public DefaultQuestEffectServices(
        IQuestInventory? inventory = null,
        IQuestReputationService? reputation = null,
        Action<string>? unlockArea = null,
        Action<string>? storyEvent = null,
        Action<string, string>? globalFlag = null,
        Action<string, QuestValue>? globalVariable = null)
    {
        _inventory = inventory; _reputation = reputation; _unlockArea = unlockArea; _storyEvent = storyEvent;
        _globalFlag = globalFlag; _globalVariable = globalVariable;
    }
    public bool TryGrantItem(string id, int q) => (_inventory ?? throw new InvalidOperationException("Quest Inventory service is not configured.")).TryGrant(id, q);
    public bool TryTakeItem(string id, int q) => (_inventory ?? throw new InvalidOperationException("Quest Inventory service is not configured.")).TryTake(id, q);
    public void ModifyReputation(string npcId, float delta) => (_reputation ?? throw new InvalidOperationException("Quest Reputation service is not configured.")).Modify(npcId, delta);
    public void UnlockArea(string id) => (_unlockArea ?? throw new InvalidOperationException("Quest World unlock service is not configured."))(id);
    public void EmitStoryEvent(string id) => (_storyEvent ?? throw new InvalidOperationException("Quest Story Event service is not configured."))(id);
    public void SetGlobalFlag(string key, string value) => (_globalFlag ?? throw new InvalidOperationException("Quest global flag service is not configured."))(key, value);
    public void SetGlobalVariable(string key, QuestValue value) => (_globalVariable ?? throw new InvalidOperationException("Quest global variable service is not configured."))(key, value);
}
