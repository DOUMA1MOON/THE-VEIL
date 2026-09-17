namespace GameHost.Android;

using GameHost.Runtime;

public static class AndroidGameHostFactory
{
    public static AndroidGameHost Create()
        => new(DefaultGameHostComposition.Create().CreateRuntime());
}
