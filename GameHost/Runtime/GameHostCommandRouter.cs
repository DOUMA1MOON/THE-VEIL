namespace GameHost.Runtime;

using GameHost.Runtime.Modes;

public sealed class GameHostCommandRouter
{
    private readonly GameSessionState _state;
    private readonly IGameModeRuntime _modes;

    public GameHostCommandRouter(GameSessionState state, IGameModeRuntime? modes = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _modes = modes ?? new GameModeRuntime();
    }

    public void NewGame() { _modes.Enter(GameModeRuntimeKind.Story); _state.Enter(GameSessionMode.NewGame); }
    public void Continue() { _modes.Enter(GameModeRuntimeKind.Story); _state.Enter(GameSessionMode.Continue); }
    public void FreeWorld() { _modes.Enter(GameModeRuntimeKind.FreeWorld); _state.Enter(GameSessionMode.FreeWorld); }
    public void Settings() => _state.Enter(GameSessionMode.Settings);
    public void BackToMainMenu() => _state.Enter(GameSessionMode.MainMenu);
    public void Exit() => _state.RequestExit();
}
