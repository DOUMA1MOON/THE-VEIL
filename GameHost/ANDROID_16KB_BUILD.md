# Android 16 KB build

The Android host uses `net10.0-android` so the final app uses the .NET 10 Android runtime packs, whose native runtime libraries are 16 KB compatible.

Install .NET 10 and the Android workload, then build with the existing Android SDK/JDK paths.

```powershell
dotnet --version
dotnet workload install android
$env:JAVA_HOME="C:\Program Files\Microsoft\jdk-21.0.12.101-hotspot"
$env:Path="$env:JAVA_HOME\bin;$env:Path"
dotnet build .\GameHost\GameHost.csproj -c Release "-p:AndroidSdkDirectory=C:\android-sdk" "-p:JavaSdkDirectory=C:\Program Files\Microsoft\jdk-21.0.12.101-hotspot" "-p:AndroidPackageFormat=apk"
```

Then inspect the generated APK in Android Studio > Build > Analyze APK. The previous `libmonosgen-2.0.so` 4 KB alignment warning should be gone when the .NET 10 runtime library is used.
