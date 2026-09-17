using System.Text.Json;
using ToaGame.Audio.Interfaces;
using ToaGame.Audio.Settings;
namespace ToaGame.Audio.Save;
public sealed class JsonAudioSettingsStore : IAudioSettingsStore
{
    private readonly string _path;
    private static readonly JsonSerializerOptions Options = new(){WriteIndented=true};
    public JsonAudioSettingsStore(string path)=>_path=string.IsNullOrWhiteSpace(path)?throw new ArgumentException("Path is required.",nameof(path)):path;
    public AudioSettingsData Load(){try{if(!File.Exists(_path))return new();using var s=File.OpenRead(_path);return JsonSerializer.Deserialize<AudioSettingsData>(s,Options)??new();}catch{return new();}}
    public void Save(AudioSettingsData data){var dir=Path.GetDirectoryName(Path.GetFullPath(_path));if(!string.IsNullOrEmpty(dir))Directory.CreateDirectory(dir);var tmp=_path+".tmp";using(var s=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){JsonSerializer.Serialize(s,data,Options);s.Flush(true);}File.Move(tmp,_path,true);}
}
