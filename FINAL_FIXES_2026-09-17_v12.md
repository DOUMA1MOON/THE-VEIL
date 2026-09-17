# THE VEIL v12 — Final deficiency fixes

Fixed from v11 audit:
- Added dedicated `jump.wav` and mapped Jump to it instead of reusing footsteps.
- Removed the incorrect Interact -> Nexus voice behavior; Interact now produces an interaction UI event only.
- Added OpenGL ES 2.0 per-face normal generation and directional lighting for OBJ meshes.
- Added higher-detail building, window, road-marking, tree, TOA-detail and Nexus-detail meshes.
- Added additional world detailing and character detail passes.
- Preserved RU/UZ/EN localization, Story Mode, Free World, startup sequence, controls, combat, saves and existing modular structure.

Remaining limitation:
- This is still a lightweight OpenGL ES 2.0 host using bundled/generated meshes. It is not equivalent to AAA production assets, physically based materials, skeletal animation, or a large streamed open-world engine.
- APK/device runtime validation requires an Android SDK/.NET Android build environment and a real device/emulator.
