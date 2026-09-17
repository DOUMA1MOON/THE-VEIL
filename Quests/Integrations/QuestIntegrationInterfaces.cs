using Game.Characters.Core;
using Game.Combat.Events;
using Game.NPC.Core;
using Game.World.Core;
using Game.Quests.Events;

namespace Game.Quests.Integrations;

public interface IQuestInventory
{
    bool HasItem(string itemId,int quantity=1);
    bool HasInstance(string instanceId);
    int GetQuantity(string itemId);
    bool TryGrant(string itemId,int quantity=1);
    bool TryTake(string itemId,int quantity=1);
}
public interface IQuestNpcService
{
    bool IsAlive(string npcId);
    bool Exists(string npcId);
    float GetReputation(string npcId);
    void NotifyQuestState(string npcId, string questId, QuestStateStatus status);
    bool CanReceiveQuest(string npcId, string questId, Game.NPC.Interfaces.NPCQuestContext context) => true;
    IReadOnlyList<string> GetAvailableQuestIds(string npcId, Game.NPC.Interfaces.NPCQuestContext context) => [];
    void NotifyQuestState(IReadOnlyList<string> npcIds, string questId, QuestStateStatus status, Game.NPC.Interfaces.NPCQuestContext context)
    {
        foreach (var npcId in npcIds) NotifyQuestState(npcId, questId, status);
    }
}
public interface IQuestWorldService
{
    bool IsAvailable(string worldObjectId);
    bool IsAreaUnlocked(string areaId);
    bool TryGetPosition(string objectId,out WorldCoordinate position);
}
public interface IQuestCharacterService
{
    bool IsAtLocation(string locationId);
    WorldCoordinate Position { get; }
}
public interface IQuestReputationService { float Get(string key); void Modify(string key,float delta); }

public sealed class InventoryQuestAdapter : IQuestInventory
{
    private readonly Game.Inventory.Interfaces.IInventoryQuestProvider _inventory;
    public InventoryQuestAdapter(Game.Inventory.Interfaces.IInventoryQuestProvider inventory)=>_inventory=inventory??throw new ArgumentNullException(nameof(inventory));
    public bool HasItem(string id,int q=1)=>_inventory.HasItem(id,q);
    public bool HasInstance(string id)=>_inventory.HasInstance(id);
    public int GetQuantity(string id)=>_inventory.GetQuantity(id);
    public bool TryGrant(string id,int q=1)=>_inventory.TryGrant(id,q);
    public bool TryTake(string id,int q=1)=>_inventory.TryTake(id,q);
}
public sealed class NpcControllerQuestAdapter : IQuestNpcService
{
    private readonly Func<string,NPCController?> _resolve;
    private readonly Action<string,string,QuestStateStatus> _notify;
    private readonly Func<string,Game.NPC.Interfaces.NPCQuestContext,IReadOnlyList<string>>? _available;
    public NpcControllerQuestAdapter(Func<string,NPCController?> resolver, Action<string,string,QuestStateStatus> notify, Func<string,Game.NPC.Interfaces.NPCQuestContext,IReadOnlyList<string>>? availableResolver=null) { _resolve=resolver??throw new ArgumentNullException(nameof(resolver)); _notify=notify??throw new ArgumentNullException(nameof(notify)); _available=availableResolver; }
    public bool Exists(string id)=>_resolve(id)!=null;
    public bool IsAlive(string id)=>_resolve(id) is { State: not NPCState.Dead };
    public float GetReputation(string id)=>_resolve(id)?.PlayerRelationship.Reputation??0f;
    public void NotifyQuestState(string npcId,string questId,QuestStateStatus status) => _notify(npcId, questId, status);
    public IReadOnlyList<string> GetAvailableQuestIds(string npcId,Game.NPC.Interfaces.NPCQuestContext context) => _available?.Invoke(npcId,context) ?? [];
}
public sealed class CharacterQuestAdapter : IQuestCharacterService
{
    private readonly ICharacter _character;
    public CharacterQuestAdapter(ICharacter character)=>_character=character??throw new ArgumentNullException(nameof(character));
    public bool IsAtLocation(string locationId)=>string.Equals(_character.WorldPosition.LocationId,locationId,StringComparison.Ordinal);
    public WorldCoordinate Position=>new(_character.Transform.X,_character.Transform.Y,_character.Transform.Z);
}
public sealed class WorldQuestAdapter : IQuestWorldService
{
    private readonly IWorldReadService _world;
    public WorldQuestAdapter(IWorldReadService world)=>_world=world??throw new ArgumentNullException(nameof(world));
    public bool IsAvailable(string id)
    {
        try
        {
            var wid=WorldId.Create(id);
            if(_world.TryGetRegion(wid,out var region))return region.Availability==TerritoryAvailability.Available;
            if(_world.TryGetLocation(wid,out var location))return location.Availability==TerritoryAvailability.Available;
            if(_world.TryGetPointOfInterest(wid,out var poi))return poi.Availability==TerritoryAvailability.Available;
        }
        catch(ArgumentException){}
        return false;
    }
    public bool IsAreaUnlocked(string id)=>IsAvailable(id);
    public bool TryGetPosition(string id,out WorldCoordinate position)
    {
        position=WorldCoordinate.Zero;try{var wid=WorldId.Create(id);if(_world.TryGetPointOfInterest(wid,out var p)){position=p.Position;return true;}if(_world.TryGetLocation(wid,out var l)){position=l.Position;return true;}}catch(ArgumentException){}return false;
    }
}
public sealed class QuestCombatSink : Game.Combat.Integration.ICombatQuestSink
{
    private readonly Action<QuestEvent> _forward;
    public QuestCombatSink(Action<QuestEvent> forward)=>_forward=forward??throw new ArgumentNullException(nameof(forward));
    public void OnCombatEvent(CombatEvent e)
    {
        var timestamp = e.Timestamp > 0 ? DateTimeOffset.FromUnixTimeMilliseconds(e.Timestamp) : DateTimeOffset.UtcNow;
        switch (e.Type)
        {
            case CombatEventType.EnemyDefeated:
            case CombatEventType.NPCDefeated:
                _forward(new(QuestEventType.CombatTargetDefeated, e.TargetId, e.ActorId, 1, e.SourceId, e.Reason ?? "death", timestamp));
                break;
            case CombatEventType.CombatCompleted:
                // Preserve EncounterId so EventSurvived/Custom objectives can target a concrete encounter.
                _forward(new(QuestEventType.EventSurvived, e.EncounterId ?? e.SourceId, e.ActorId, 1, e.SourceId, "CombatCompleted", timestamp));
                break;
        }
    }
}
public sealed class NpcQuestProviderAdapter : IQuestNpcService
{
    private readonly Func<string,Game.NPC.Interfaces.INPCQuestProvider?> _resolve;
    private readonly Func<string,bool> _alive;
    private readonly Func<string,float> _reputation;
    public NpcQuestProviderAdapter(
        Func<string,Game.NPC.Interfaces.INPCQuestProvider?> resolver,
        Func<string,bool>? aliveResolver=null,
        Func<string,float>? reputationResolver=null)
    {
        _resolve=resolver??throw new ArgumentNullException(nameof(resolver));
        _alive=aliveResolver??(_=>false);
        _reputation=reputationResolver??(_=>0f);
    }
    public bool Exists(string id)=>_resolve(id)!=null;
    public bool IsAlive(string id)=>_alive(id);
    public float GetReputation(string id)=>_reputation(id);
    public void NotifyQuestState(string npcId,string questId,QuestStateStatus status)=>_resolve(npcId)?.OnQuestStateChanged(questId,status.ToString());
    public bool CanReceiveQuest(string npcId,string questId,Game.NPC.Interfaces.NPCQuestContext context)
        => _resolve(npcId)?.CanReceiveQuest(questId,context)==true;
    public IReadOnlyList<string> GetAvailableQuestIds(string npcId,Game.NPC.Interfaces.NPCQuestContext context)
        => _resolve(npcId)?.GetAvailableQuestIds(context) ?? [];
    public void NotifyQuestState(IReadOnlyList<string> npcIds,string questId,QuestStateStatus status,Game.NPC.Interfaces.NPCQuestContext context)
    {
        foreach(var npcId in npcIds) _resolve(npcId)?.OnQuestStateChanged(questId,status.ToString());
    }
}
