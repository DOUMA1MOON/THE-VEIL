# THE VEIL 3D runtime

The Android host now includes a dependency-free playable 3D presentation layer. It renders a star field, terrain/grid, buildings, TOA and Nexus character representations, camera look, movement, sprint state, combat/aim HUD and touch controls.

Production engine assets can replace the renderer without changing the gameplay module contracts. OBJ scene assets and world_scene.json are included so the 3D entities are real model files rather than documentation-only references.


## Runtime gameplay integration (v9 patch)
- OpenGL ES 2.0 perspective scene.
- Player movement/camera/walk/sprint/crouch/jump.
- Combat loop: magazine, reload, attack cooldown, range hit, target health and defeat event.
- Inventory/Quest/Map/Pause overlays are functional host UI states.
- Story/Free World modes share the same runtime scene.
