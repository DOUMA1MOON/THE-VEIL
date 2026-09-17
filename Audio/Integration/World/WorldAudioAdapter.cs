using ToaGame.Audio.Core;
using ToaGame.Audio.Definitions;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Integration.World;
public interface IWorldAudioEvents { IDisposable Subscribe(Action<WorldAudioSignal> handler); }
public readonly record struct WorldAudioSignal(string? RegionId,string? LocationId,string? EnvironmentId,bool IsInterior,WeatherState Weather,float WeatherIntensity,float WindStrength,DayPhase DayPhase,IReadOnlyCollection<string> Tags);
public sealed class WorldAudioAdapter:IAudioIntegrationAdapter
{
 private readonly IWorldAudioEvents _source; private readonly IAmbientAudioProvider _ambient; public WorldAudioAdapter(IWorldAudioEvents source,IAmbientAudioProvider ambient){_source=source;_ambient=ambient;}
 public IDisposable Connect(AudioRuntime runtime)=>_source.Subscribe(e=>_ambient.SetContext(new AmbientContext(e.RegionId,e.LocationId,e.EnvironmentId,e.IsInterior,e.Weather,e.WeatherIntensity,e.WindStrength,e.DayPhase,e.Tags)));
}
