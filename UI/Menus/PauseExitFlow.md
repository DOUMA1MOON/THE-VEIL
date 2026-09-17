# Pause / Exit Flow

During gameplay, Pause opens a transparent rounded glass panel with exactly two primary actions:

1. Settings — opens the full settings screen.
2. Save & Exit — saves the active mode and returns to the main menu.

The flow is valid for both Story and Free World.

After returning to the main menu:
- Story with a save shows Continue and New Game.
- Free World with a save shows Continue and Free World/New Session according to the UI contract.
- Starting a new Story session resets only that Story progression.
- Starting a new Free World session resets only that Free World state.
- Settings remain separate and are not erased by a game-save reset.
