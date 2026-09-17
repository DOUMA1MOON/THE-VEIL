# Startup Intro

The game opens with a calm cinematic startup sequence:

1. `TOA CORPORATION` logo fades in and out.
2. Existing `app.title` is shown. Its value is intentionally NOT changed in this stage.
3. Localized motto is shown: "Our limitation is our thoughts."

The first ever launch uses Russian. After the player has entered the game once, the saved language is used on subsequent launches. Changing language to Uzbek or English therefore changes the startup title/motto text as well as the rest of the UI.

The logo asset is stored at `Branding/toa_corp_logo_reference.png`.

This module defines the sequence and localization contract. Actual rendering/animation is resolved by the engine UI adapter.
