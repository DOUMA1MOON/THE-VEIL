# TOA Audio — Production Audio Foundation

This module is intentionally engine-agnostic. It provides contracts and orchestration for a large open-world game's audio layer without owning World/NPC/Combat/Dialogue/Nexus logic.

## Integration status

The available project files were inspected before generation. The Library did **not** contain the requested World, Characters, NPC, Combat, Inventory, Quests, Dialogue and game-runtime Nexus module sources/interfaces; the files available for inspection included unrelated Android/MIND Protocol code and Nexus documentation. Therefore this package does not invent or silently replace those contracts. Integration adapters are explicit seams and must be bound to the real project event buses/interfaces when those modules are supplied.

## Design

- No giant AudioManager.
- Core contracts are engine-neutral.
- Data-driven `AudioDefinition`, `VoiceDefinition`, `AudioZoneDefinition`.
- 2D/3D playback, attenuation, priority and listener contracts.
- Bus graph with Master/Music/SFX/UI/Dialogue/Ambient/Combat/NPC/Nexus/Cinematic/Environment.
- Dynamic music states with crossfade-ready transition parameter.
- Footsteps use surface data, movement state and randomized clips.
- Environment context is supplied by World through an adapter.
- Weather and Day/Night are interfaces, not dependencies.
- Voice supports RU/UZ/EN and subtitle fallback when localized voice is missing.
- Nexus has dedicated voice/protection events and states without hardcoding story judgments.
- Save uses an atomic JSON store implementation; replace with the project's Save adapter through `IAudioSettingsStore`.
- Pooling and streaming contracts prevent the core from owning an engine-specific object lifecycle.
- No hardcoded NPC/quest/location IDs.

## Required engine adapter

Implement `IAudioPlayer`, `IAudioHandle`, `IAudioListener`, `IAssetStreamer`, and optionally `IReverbProcessor` using the target engine. Then connect the existing modules through the integration interfaces. The core deliberately does not reference Unity, Unreal, FMOD, Wwise, Android MediaPlayer, etc.

## Important runtime behavior

Missing voice assets do not throw: `VoiceSystem` emits `SubtitleFallbackRequested` when a subtitle localization key exists. Music state changes are ignored when already active, preventing needless restarts. Priority/max-instance/attenuation are carried by definitions so the engine adapter can implement voice limiting and distance culling.

## Verification

`Audio.Tests.AudioRuntimeTests.RunAll()` covers bus gain, event subscription, settings persistence and spatial distance calculations. Full integration verification requires the real game modules and their project/engine adapter.

### Generation hardening
- Runtime enforces `MaxInstances` and replaces the oldest lowest-priority instance first.
- Voice localization resolves only the requested language; missing voice triggers subtitle fallback.
- Voice completion is surfaced when the backend provides `IAudioCompletionHandle`.
- Environment audio can react to interior/weather/day-phase context and optional reverb processing.
- `AudioZoneManager` provides priority-based zone selection, ambience, music and reverb hooks.
- `CachedAudioStreamer` provides reference-counted lazy asset caching around an engine-specific streamer.
- Definitions are validated before playback.
