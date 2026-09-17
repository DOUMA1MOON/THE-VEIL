using System.Text.Json;
using System.Text.Json.Serialization;

namespace Game.Dialogue.Save;

public sealed class JsonDialogueSaveSerializer : IDialogueSaveSerializer
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };
    public string Serialize(DialogueSaveData data) => JsonSerializer.Serialize(data, _options);
    public DialogueSaveData Deserialize(string json) =>
        JsonSerializer.Deserialize<DialogueSaveData>(json, _options) ?? throw new InvalidOperationException("Dialogue save is empty or invalid.");
}