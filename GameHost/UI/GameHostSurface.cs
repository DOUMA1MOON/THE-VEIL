namespace GameHost.UI;

public sealed class GameHostSurface
{
    public bool IsAttached { get; private set; }

    public void Attach() => IsAttached = true;
    public void Detach() => IsAttached = false;
}
