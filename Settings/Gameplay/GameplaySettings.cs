namespace ToaGame.Settings.Gameplay;
public enum Difficulty { Easy, Normal, Hard, Extreme }
public interface IGameplaySettingsBridge { void Apply(GameplaySettings settings); }
public sealed record GameplaySettings(Difficulty Difficulty,bool Subtitles,int SubtitleSize,bool Hints,bool Autosave,bool Assistance);
