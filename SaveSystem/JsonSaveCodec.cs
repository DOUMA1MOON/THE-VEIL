using System.Text.Json;
using System.Text.Json.Serialization;

namespace Game.SaveSystem;

public sealed class JsonSaveCodec : ISaveCodec
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    public byte[] Encode(SaveData save) => JsonSerializer.SerializeToUtf8Bytes(save, Options);
    public SaveData Decode(byte[] bytes) => JsonSerializer.Deserialize<SaveData>(bytes, Options)
        ?? throw new InvalidDataException("Save payload is empty or invalid JSON.");
}
