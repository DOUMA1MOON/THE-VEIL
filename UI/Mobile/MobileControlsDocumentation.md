# Mobile controls

This layer provides engine-agnostic touch-control contracts for the Android/game host.

## Controls
- Virtual joystick: movement and direction.
- Jump button.
- Run/sprint button.
- Crouch button.

## Responsive layout
The layout is recalculated from the actual screen width, height, density and safe-area insets. Controls therefore scale and reposition for different phone/tablet sizes and portrait/landscape modes.

## Integration
`MobileControlBindings` maps the touch state to the existing `IMovementController` instead of changing the Characters architecture.

The host/engine UI layer is responsible for rendering touch widgets and forwarding touch events into `MobileInputState`.

No existing gameplay module needs to know about Android touch APIs.
