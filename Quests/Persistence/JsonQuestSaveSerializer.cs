using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Game.Quests.Core;

namespace Game.Quests.Persistence;

public sealed class JsonQuestSaveSerializer : IQuestSaveSerializer
{
    private readonly JsonSerializerOptions _options=new()
    {
        WriteIndented=true,
        PropertyNameCaseInsensitive=true,
        Converters={new JsonStringEnumConverter()}
    };
    public string Serialize(QuestSaveData data)=>JsonSerializer.Serialize(data,_options);
    public QuestSaveData Deserialize(string json)=>JsonSerializer.Deserialize<QuestSaveData>(json,_options)??throw new InvalidDataException("Quest save is empty or invalid.");
}
