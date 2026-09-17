namespace GameHost.Adapters;

using GameHost.ThreeD;

public sealed class ThreeDAdapter : SystemAdapterBase
{
    private readonly IThreeDRuntime _runtime;

    public ThreeDAdapter(IThreeDRuntime? runtime = null) => _runtime = runtime ?? new ThreeDRuntime();
    public override string Name => "ThreeD";
    public IThreeDRuntime Runtime => _runtime;

    public override Task InitializeAsync(CancellationToken cancellationToken = default)
        => InitializeCoreAsync(cancellationToken);

    private async Task InitializeCoreAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (IsInitialized) return;
        await _runtime.InitializeAsync(cancellationToken).ConfigureAwait(false);
        await base.InitializeAsync(cancellationToken).ConfigureAwait(false);
    }

    public override async Task ShutdownAsync(CancellationToken cancellationToken = default)
    {
        if (!IsInitialized && !_runtime.IsInitialized) return;
        await _runtime.ShutdownAsync(cancellationToken).ConfigureAwait(false);
        await base.ShutdownAsync(cancellationToken).ConfigureAwait(false);
    }
}
