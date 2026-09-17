# Characters ↔ World Integration

World is the authoritative spatial layer. Characters must not create a second map, coordinate system, region database or location hierarchy.

## Contract

World implements `IWorldCharacterContext`:

```text
TryGetPosition(characterId, out position)
TrySetPosition(characterId, transform, out position)
GetSurfaceAt(transform)
IsPositionValid(transform)
```

Characters sends engine-neutral `CharacterTransformData`. World translates this to its own spatial/physics representation and returns stable location IDs plus the current surface.

## Movement

`CharacterMovementController` requires `IWorldCharacterContext`. It calculates movement intent and a proposed transform, then calls World for validation and acceptance. It does not perform collision detection or maintain a physics map.

Surface types exposed at the boundary are:

- Asphalt
- Concrete
- Ground
- Grass
- Sand
- Snow
- Mud
- Rock
- Wood
- Water

Future Audio can use the surface value for footsteps without changing Characters.

## Location data

Characters keeps only stable references:

- `RegionId`
- `LocationId`
- optional `PointOfInterestId`

Names and hierarchical location data remain in World.
