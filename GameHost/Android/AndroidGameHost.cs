namespace GameHost.Android;

using GameHost.Runtime;

public sealed class AndroidGameHost
{
    public const string Platform = "Android";
    public const string PackageId = "com.toacorp.theveil";

    public GameHostRuntime Runtime { get; }

    public AndroidGameHost(GameHostRuntime runtime)
    {
        Runtime = runtime ?? throw new ArgumentNullException(nameof(runtime));
    }

    public Task StartAsync(CancellationToken cancellationToken = default)
        => Runtime.StartAsync(cancellationToken);

    public Task StopAsync(CancellationToken cancellationToken = default)
        => Runtime.StopAsync(cancellationToken);
}
