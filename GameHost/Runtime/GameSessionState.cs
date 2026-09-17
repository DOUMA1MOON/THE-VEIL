namespace GameHost.Runtime;

/// <summary>Host-level navigation state. Gameplay modules remain authoritative for their own state.</summary>
public enum GameSessionMode
{
    MainMenu,
    NewGame,
    Continue,
    FreeWorld,
    Settings
}

public sealed class GameSessionState
{
    public GameSessionMode Mode { get; private set; } = GameSessionMode.MainMenu;
    public bool ExitRequested { get; private set; }

    public event Action<GameSessionMode>? ModeChanged;
    public event Action? ExitRequestedChanged;

    public void Enter(GameSessionMode mode)
    {
        if (!Enum.IsDefined(mode))
            throw new ArgumentOutOfRangeException(nameof(mode));
        if (ExitRequested && mode != GameSessionMode.MainMenu)
            throw new InvalidOperationException("Cannot enter a game session after exit was requested.");
        if (Mode == mode && !ExitRequested)
            return;
        Mode = mode;
        ExitRequested = false;
        ModeChanged?.Invoke(mode);
    }

    public void RequestExit()
    {
        ExitRequested = true;
        ExitRequestedChanged?.Invoke();
    }
}
