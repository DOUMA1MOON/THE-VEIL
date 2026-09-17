# Localization module

Production-oriented, data-driven RU/UZ/EN localization layer for the game.

## Current architecture evidence
The module is implemented in C# and remains a standalone localization layer. It does not duplicate gameplay systems; integration folders expose thin adapter contracts implemented by the authoritative game modules.

## Design
- `LocalizationKey`: stable, namespaced key.
- `LocalizedText`: key + interpolation parameters.
- `Language`: RU/UZ/EN.
- `LocalizationEntry`: immutable RU/UZ/EN entry.
- `LocalizationProvider`: lookup, formatting, fallback, language switching.
- `LocalizationValidator`: missing/duplicate/empty/broken-reference/placeholder checks, including malformed placeholder syntax.
- `LocalizationReferenceRegistry`: explicit runtime registry for keys consumed by real game modules.
- `LocalizationReferenceScanner`: static C#-source scanner for common literal key usages, allowing CI/build validation against actual caller source.
- `LocalizationSaveAdapter`: persists selected language through an existing Save System; no second save database is created.
- `LocalizationEvents`: language-change event without coupling to UI.
- Integration adapters: World, Characters, NPC, Combat, Inventory, Quests, Dialogue, Nexus, Audio.

## Data format
Translations live in `Entries/*.properties`. Keys are stable and text is data-driven; game/Core code never branches on language.

## Fallback
The provider falls back to RU only when the requested translation is missing. Validation still reports that entry as incomplete.

## Validation and integration policy
- Properties are parsed with duplicate-key detection instead of `java.util.Properties`, which would silently overwrite duplicate declarations.
- `LocalizationValidator` checks key syntax, missing/empty RU/UZ/EN values, duplicate keys, malformed placeholder syntax, placeholder parity, forbidden placeholder markers, and broken references through `validateReferences`.
- `LocalizationReferenceRegistry` can be populated by real modules; `LocalizationReferenceScanner` can scan their C# source before packaging to catch missing catalog keys.
- Quests uses one adapter contract only; no duplicate Quest localization interface is shipped.

## Important limitation
This package was validated against the project files actually available in the Library. The concrete source for the named large modules was not available, so those modules are represented by non-invasive contracts rather than invented implementations. This avoids breaking or duplicating existing systems.
