using ToaGame.Audio.Interfaces;

namespace ToaGame.Audio.Buses;

public static class AudioBusIds
{
    public const string Master="Master", Music="Music", SFX="SFX", UI="UI", Dialogue="Dialogue", Ambient="Ambient", Combat="Combat", NPC="NPC", Nexus="Nexus", Cinematic="Cinematic", Environment="Environment";
    public static readonly string[] All={Master,Music,SFX,UI,Dialogue,Ambient,Combat,NPC,Nexus,Cinematic,Environment};
}
public sealed class AudioBus : IAudioBus
{
    public string Id { get; }
    public float Volume { get; set; } = 1f;
    public bool Muted { get; set; }
    public bool Enabled { get; set; } = true;
    public AudioBus(string id) => Id=id;
}
public sealed class AudioBusGraph
{
    private readonly Dictionary<string,AudioBus> _buses = AudioBusIds.All.ToDictionary(x=>x,x=>new AudioBus(x));
    public IReadOnlyDictionary<string,AudioBus> Buses => _buses;
    public AudioBus Get(string id) => _buses.TryGetValue(id,out var b) ? b : throw new KeyNotFoundException($"Unknown audio bus '{id}'.");
    public float EffectiveGain(string category)
    {
        var master=Get(AudioBusIds.Master); var local=_buses.TryGetValue(category,out var b)?b:master;
        if (!master.Enabled || master.Muted || !local.Enabled || local.Muted) return 0f;
        return Math.Clamp(master.Volume*local.Volume,0f,1f);
    }
}
