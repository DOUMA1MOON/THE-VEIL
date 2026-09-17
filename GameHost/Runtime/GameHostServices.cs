using GameHost.Audio;
using GameHost.Input;
using GameHost.Runtime.Modes;
using GameHost.ThreeD;

namespace GameHost.Runtime;

public sealed class GameHostServices
{
    public IMobileInputRouter Input { get; } = new MobileInputRouter();
    public IGameModeRuntime Modes { get; } = new GameModeRuntime();
    public IThreeDSceneRuntime Scene { get; } = new ThreeDSceneRuntime();
    public IAudioAssetRegistry Audio { get; } = new AudioAssetRegistry();

    public GameHostServices() => DefaultAudioManifest.RegisterRequired(Audio);
}
