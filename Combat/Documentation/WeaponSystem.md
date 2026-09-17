# Weapon System

Weapon definitions are immutable data. Runtime fire/reload state is held by `WeaponSystem` and can be backed by Inventory providers.

Supported families: fists, melee, pistol, rifle, shotgun, sniper, throwable and special.

Ranged providers may implement hitscan, projectile collision, spread, recoil, falloff and penetration without changing Combat's core attack pipeline.
