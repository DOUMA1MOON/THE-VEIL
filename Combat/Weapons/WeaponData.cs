using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Weapons;
public sealed record WeaponData(
    string WeaponId, WeaponType WeaponType, float Damage, float Range, float RateOfFire,
    int MagazineSize, float ReloadTime, float Recoil, float Spread, float CriticalChance,
    string? AnimationId=null, string? AudioId=null, string? VisualId=null,
    bool IsProjectile=false, float ProjectileSpeed=0f, float Penetration=0f);
