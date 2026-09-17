# Validation

The module is designed for .NET 8 and has no third-party dependencies.

Checks performed during packaging:

- required World directories are present;
- no absolute filesystem paths are used by the module;
- World has no references to future gameplay modules;
- IDs are validated globally across regions, locations, POIs and roads;
- region/location/POI/road references are validated;
- road topology requires at least two waypoints;
- localized text is represented by stable keys.

A .NET build was not available in the packaging environment, so compilation cannot be claimed without running `dotnet build` in a .NET 8 SDK environment.
