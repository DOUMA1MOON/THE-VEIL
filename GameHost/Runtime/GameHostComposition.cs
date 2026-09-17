namespace GameHost.Runtime;

using GameHost.Adapters;

public sealed class GameHostComposition
{
    public IReadOnlyList<ISystemAdapter> Adapters { get; }

    public GameHostComposition(IEnumerable<ISystemAdapter> adapters)
    {
        Adapters = adapters?.ToArray() ?? throw new ArgumentNullException(nameof(adapters));
    }

    public GameHostRuntime CreateRuntime() => new(Adapters);
}
