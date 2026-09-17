using ToaGame.Audio.Core;
using ToaGame.Audio.Definitions;
using ToaGame.Audio.Interfaces;
using ToaGame.Audio.Save;
using ToaGame.Audio.Settings;

namespace ToaGame.Audio.Tests;

public static class AudioRuntimeTests
{
    public static void RunAll(){BusGraph();EventBus();SettingsRoundTrip();SpatialMath();DefinitionValidation();PrioritySelection();}
    private static void BusGraph(){var g=new Buses.AudioBusGraph();g.Get(Buses.AudioBusIds.Master).Volume=.5f;g.Get(Buses.AudioBusIds.SFX).Volume=.4f;if(Math.Abs(g.EffectiveGain(Buses.AudioBusIds.SFX)-.2f)>.0001)throw new Exception("Bus gain failed");}
    private static void EventBus(){var b=new AudioEventBus();var n=0;using var s=b.Subscribe<int>(_=>n++);b.Publish(1);if(n!=1)throw new Exception("Event bus failed");}
    private static void SettingsRoundTrip(){var p=Path.Combine(Path.GetTempPath(),"toa_audio_test.json");var store=new JsonAudioSettingsStore(p);var x=new AudioSettingsData(MasterVolume=.7f,MusicVolume=.2f);store.Save(x);var y=store.Load();if(Math.Abs(y.MasterVolume-.7f)>.0001)throw new Exception("Save failed");File.Delete(p);}
    private static void SpatialMath(){var c=new Spatial.SpatialCalculator();var s=c.Calculate(new(new(0,0,0),new(0,0,1),new(0,1,0)),new(new(5,0,0),new(0,0,1),new(0,1,0)),new(1,10,1));if(s.Distance<4.9f||s.Distance>5.1f)throw new Exception("Spatial failed");}
    private static void DefinitionValidation(){var d=new AudioDefinition(new AudioId("test"),Buses.AudioBusIds.SFX,new[]{"clip"},MaxInstances:2);AudioDefinitionValidator.Validate(d);}
    private static void PrioritySelection(){var player=new FakePlayer();var store=new MemoryStore();var repo=new FakeRepo();var runtime=new AudioRuntime(player,store,repo);var low=repo.Def with {Priority=AudioPriority.Low,MaxInstances=1};var high=low with {Priority=AudioPriority.High};runtime.Play(low,new AudioPlayRequest());runtime.Play(high,new AudioPlayRequest());if(player.Played.Count!=2||!player.Played[0].Stopped)throw new Exception("Priority replacement failed");}
    private sealed class MemoryStore:IAudioSettingsStore{public AudioSettingsData Load()=>new();public void Save(AudioSettingsData d){}}
    private sealed class FakeRepo:IAudioDefinitionRepository{public AudioDefinition Def=new(new AudioId("test"),Buses.AudioBusIds.SFX,new[]{"clip"});public bool TryGet(AudioId id,out AudioDefinition definition){definition=Def;return true;}public bool TryGetVoice(AudioId id,out VoiceDefinition definition){definition=null!;return false;}}
    private sealed class FakePlayer:IAudioPlayer{public List<FakeHandle> Played{get;}=new();public IAudioHandle Play(AudioDefinition d,AudioPlayRequest r){var h=new FakeHandle();Played.Add(h);return h;}public void Stop(IAudioHandle h,float fadeSeconds=0){h.Stop(fadeSeconds);}}
    private sealed class FakeHandle:IAudioHandle{public bool Stopped{get;private set;}public bool IsPlaying=>!Stopped;public void Stop(float fadeSeconds=0){Stopped=true;}}
}
