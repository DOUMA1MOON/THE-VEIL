using Game.Quests.Core;
using Game.Quests.Persistence;

namespace Game.Quests.Integrations;

public sealed class QuestSaveIntegration
{
    private readonly QuestManager _quests; private readonly IQuestSaveSerializer _serializer;
    public QuestSaveIntegration(QuestManager quests,IQuestSaveSerializer serializer){_quests=quests??throw new ArgumentNullException(nameof(quests));_serializer=serializer??throw new ArgumentNullException(nameof(serializer));}
    public string CaptureJson()=>_serializer.Serialize(_quests.CaptureSave());
    public void RestoreJson(string json)=>_quests.RestoreSave(_serializer.Deserialize(json));
}
