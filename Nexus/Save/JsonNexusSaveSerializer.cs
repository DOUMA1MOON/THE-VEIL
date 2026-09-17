namespace Game.Nexus.Save;
using System.Text.Json;
using System.Text.Json.Serialization;
public sealed class JsonNexusSaveSerializer:INexusSaveSerializer
{
    private readonly JsonSerializerOptions _options=new(){WriteIndented=true,PropertyNameCaseInsensitive=true,Converters={new JsonStringEnumConverter()}};
    public string Serialize(NexusSaveData data)=>JsonSerializer.Serialize(data,_options);
    public NexusSaveData Deserialize(string json)=>JsonSerializer.Deserialize<NexusSaveData>(json,_options)??throw new InvalidDataException("Nexus save is empty or invalid.");
}
public sealed class NexusSaveIntegration
{
    private readonly INexusSaveProvider _provider; private readonly INexusSaveSerializer _serializer;
    public NexusSaveIntegration(INexusSaveProvider provider,INexusSaveSerializer serializer){_provider=provider??throw new ArgumentNullException(nameof(provider));_serializer=serializer??throw new ArgumentNullException(nameof(serializer));}
    public string CaptureJson()=>_serializer.Serialize(_provider.Capture());
    public void RestoreJson(string json)=>_provider.Restore(_serializer.Deserialize(json));
}
