# Extension guide

1. Add new regions as `WorldRegion` data; do not alter registry architecture.
2. Add new cities/villages by deriving from `WorldLocation` through the existing specialized type pattern.
3. Add new POIs as data entries with stable IDs.
4. Add roads by defining waypoints and connected IDs; route algorithms belong in a later navigation/transport layer.
5. Keep player-facing text as localization keys.
6. Keep mutable gameplay state outside immutable world definitions where possible; persist changes by stable `WorldId`.
7. Do not introduce references to future module namespaces into this project.
8. Keep engine-specific streaming/rendering code in an adapter layer outside the domain model.
