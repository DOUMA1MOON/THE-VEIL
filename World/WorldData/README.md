# World Data

World data is intentionally separate from runtime logic.

Recommended future layout:

- `Definitions/` — region, location, road and POI data sources.
- `Schemas/` — validation schemas.
- `Sources/` — imported/authoring data when the project chooses a concrete pipeline.

No future gameplay module is required by World.
