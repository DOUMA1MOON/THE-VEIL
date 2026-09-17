# Settings module

Production-oriented, data-driven settings core for the TOA game project.

## Build layout

- `Settings.csproj` is the runtime/library project.
- `Tests/Settings.Tests.csproj` is a separate executable test project referencing the runtime project.
- `Settings.sln` contains both projects.

The test sources are explicitly excluded from the runtime library project, so `Tests/Program.cs` cannot turn the library into an accidental executable.

## Scope

Graphics, Audio integration, Controls, Gameplay, Accessibility, Language, Interface and Save preferences are represented as definitions and runtime adapters. The module does not create a second AudioManager, does not own game progress, and does not implement quest/NPC/combat logic.

## Validation and persistence

Resolution and control bindings are validated before application. Settings persistence uses an isolated store. Corrupt JSON is backed up before defaults are restored; persistence failures surface as `SettingsPersistenceException`.

## Verification

The archive was structurally inspected. A full `dotnet build/test` is only considered verified when the .NET SDK and project dependencies are available in the execution environment; this package does not claim a successful build without that runtime verification.
