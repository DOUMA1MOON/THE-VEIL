# Validation and lifecycle invariants

- Entity IDs must be registered before attack execution.
- Characters/NPC own authoritative state; Combat mirrors terminal/injury/combat state through `ICombatStateChangeNotifier`.
- Re-registration removes the old binding before adding the new one.
- Unregistration removes Combat, World, stamina, permission, weapon runtime and state-event bindings.
- Unknown faction is not hostile by default.
- `AttackRejected` is reserved for validation/resource failures; `AttackMissed` means an accepted attack produced no hit.
- `ICombatReloadProvider` is the preferred atomic Inventory reload boundary.
- Projectile objects must be returned to `ICombatObjectPool<T>` at most once.

## v10 hardening
- World/entity registrations reject silent replacement.
- NPC/Character integrations resolve current authoritative state on every event.
- Terminal state transitions cannot be reopened through the public transition API.
- Threat decay is finite and clamped to non-negative values.
- Defense profiles sanitize non-finite and out-of-range values at registration.
- Combat timestamps use a single positive-timestamp clock resolver.
- Non-lethal policy clamps damage strictly below current health.
