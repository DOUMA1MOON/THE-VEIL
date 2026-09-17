using Android.App;
using Android.Runtime;

namespace ToaGame.GameHost.Android;

[Application]
public sealed class MainApplication : Application
{
    public MainApplication(nint handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }
}
