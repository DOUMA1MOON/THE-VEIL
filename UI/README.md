# UI Module

Standalone, presentation-only UI module for a large 3D open-world game.

## Design goals
- No duplicated gameplay systems.
- No direct ownership of World, Inventory, Quests, Dialogue, SaveSystem, Settings, Localization or Audio state.
- Integration through interfaces, events and immutable view models.
- PC + Controller ready; input layer is abstracted so a Mobile adapter can be added later.
- Dark futuristic glassmorphism visual system with restrained neon accents.
- RU / UZ / EN through the existing Localization contract.
- Nexus/TOA presentation is isolated behind `NexusUiGateway`.

## Important integration rule
The existing modules remain authoritative. This package only consumes their public contracts.

Where the real project's APIs are not present in the available source snapshot, adapters intentionally use interfaces rather than guessing concrete classes. This prevents accidental coupling and preserves existing modules.

## Suggested integration
1. Register `UiRuntime` once at the game/application composition root.
2. Provide adapters implementing `Integration/*Gateway.cs`.
3. Forward existing module events into `UiEventBus`.
4. Bind screens to presenters/ViewModels.
5. Route localization/audio/settings/save actions back to the existing modules.
6. Do not add a second manager for any existing subsystem.

## Verification status
Static structure/tests are included. Runtime integration with the actual 3D engine and the named external modules requires their real source/API contracts to be present in the build.


## Mobile controls
The `Mobile/MobileControlLayoutCalculator` provides responsive, safe-area-aware layout for the virtual joystick and action buttons. `MobileInputState` and `MobileControlBindings` bridge touch input to the existing character movement interface without introducing Android dependencies into gameplay modules.
