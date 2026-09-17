# Optional Dialogue integration

The unified package intentionally does not include the Dialogue module because it was not part of the supplied modules.

`NexusDialogueIntegration.optional.cs` is retained as the original integration adapter, but is not compiled by the SDK while the Dialogue module is absent. This prevents a missing external project/namespace from causing build failures.

When the real Dialogue module is added to the same solution, the adapter can be restored to `NexusDialogueIntegration.cs` and its project reference added to `Nexus.csproj` without changing the Nexus module architecture.
