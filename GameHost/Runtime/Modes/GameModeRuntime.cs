namespace GameHost.Runtime.Modes;

public enum GameModeRuntimeKind { Story, FreeWorld }

public sealed record GameModeRuntimeState(GameModeRuntimeKind Mode, bool PlayerControlsEnabled, bool CombatEnabled, bool StoryProgressionEnabled, bool SaveEnabled);

public interface IGameModeRuntime
{
    GameModeRuntimeState State { get; }
    void Enter(GameModeRuntimeKind mode);
}

public sealed class GameModeRuntime : IGameModeRuntime
{
    public GameModeRuntimeState State { get; private set; } = new(GameModeRuntimeKind.Story, false, true, true, true);
    public void Enter(GameModeRuntimeKind mode) => State = mode switch
    {
        GameModeRuntimeKind.Story => new(mode, true, true, true, true),
        GameModeRuntimeKind.FreeWorld => new(mode, true, false, false, true),
        _ => throw new ArgumentOutOfRangeException(nameof(mode))
    };
}
