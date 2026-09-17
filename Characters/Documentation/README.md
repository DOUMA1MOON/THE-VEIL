# Characters

Second project module: the reusable character foundation.

The module is engine-neutral and GitHub-safe. It is intentionally limited to `Characters/` and contains no future gameplay systems.

## Required World integration

Create a World adapter implementing `Game.Characters.Interfaces.IWorldCharacterContext`, then pass it to `PlayerCharacterFactory.Create(...)` and `CharacterMovementController`.

## Canonical player definition

The returning former-soldier hero is represented only by a `CharacterDefinition` supplied by the game/bootstrap layer. The hero's name is not hardcoded in Characters.

## Build note

This package targets .NET 8. A full build requires a .NET SDK in the environment.
