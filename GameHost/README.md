# THE VEIL Android Host

Android host layer for the existing GAME modules.

IMPORTANT:
- Existing modules are consumed through ProjectReference.
- Existing module source files and architecture are not modified by this host.
- The host provides a real Android MainActivity/MainApplication entry point.
- Release builds are configured to produce an APK.

Target: net10.0-android
Application ID: com.toacorp.theveil

Build:
    dotnet restore GameHost.csproj
    dotnet build GameHost.csproj -c Release

The APK is produced only if the .NET Android workload/SDK required by the environment is installed.

This host is still a foundation: it does not claim to be the finished 3D game or a Unity/Unreal runtime.


## Android manifest fix

The Android host now includes an explicit `GameHost/Android/AndroidManifest.xml`
and the project explicitly points `AndroidManifest` to that file. This avoids
the missing-manifest failure during .NET Android tooling initialization.

On Windows, after installing/configuring the Android SDK and JDK, the included
`build-android.ps1` can be used to restore, build Release, and verify that an
APK was actually produced.


## Android 16 KB page-size compatibility

The Android host targets `net10.0-android`. This is intentional: the .NET 8 Android runtime can package native runtime libraries with 4 KB ELF alignment, while current .NET 10 Android runtime packs provide 16 KB-compatible native runtime libraries. Google requires 16 KB support for apps targeting Android 15/API 35 and higher.

The game modules remain on their existing target frameworks; only the Android host target was raised so the final Android runtime/packaging uses the newer compatible native runtime.


## Startup sequence
The Android entry point now runs the required startup order on every launch: TOA CORP logo, THE VEIL logo, localized motto, then the localized main-menu labels. The host remains a foundation and does not claim to implement the production 3D renderer.
