# Test plan

Automated contract tests cover local UI invariants only.

Integration tests that must be executed in the real project:
- every screen opens/closes;
- Back stack;
- keyboard/mouse navigation;
- controller focus traversal and activation;
- localization refresh RU/UZ/EN;
- Settings read/write through Settings module;
- Save/Load/Delete/Overwrite and error states through SaveSystem;
- Inventory/Quests/Dialogue data refresh;
- Nexus overlay;
- Audio event routing;
- HUD event updates;
- notifications;
- broken-reference scan;
- duplicate-manager scan.

No runtime test is claimed here because the actual engine and complete existing module sources/API implementations were not available in the retrieved project snapshot.
