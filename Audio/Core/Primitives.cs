namespace ToaGame.Audio.Core;

public readonly record struct AudioId(string Value) { public override string ToString() => Value; }
public readonly record struct EntityId(string Value);
public readonly record struct Vector3(float X, float Y, float Z);
public enum AudioSpace { TwoD, ThreeD }
public enum AudioPriority { Ambient=0, Low=1, Normal=2, High=3, Critical=4 }
public enum SurfaceType { Unknown, Asphalt, Dirt, Stone, Metal, Wood, Water, Grass, Sand, Snow, Mud }
public enum WeatherState { Clear, Cloudy, Rain, HeavyRain, Storm, Fog, Snow, Wind }
public enum DayPhase { Morning, Day, Evening, Night }
public enum MusicState { Exploration, Village, City, Forest, Danger, Combat, Stealth, Mystery, Investigation, Story, Cinematic, Nexus, TOA, Finale, Silence }
public enum VoiceState { Normal, Humor, Analysis, Protection, Combat, Crisis, PrivateWithTOA }
public readonly record struct AudioTransform(Vector3 Position, Vector3 Forward, Vector3 Up);
public readonly record struct Attenuation(float MinDistance, float MaxDistance, float Rolloff);
