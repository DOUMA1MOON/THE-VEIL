namespace Game.Combat.Damage;

public sealed record DamageResult(
    float RequestedDamage,
    float FinalDamage,
    bool Critical,
    bool Blocked,
    bool Dodged,
    bool Parried,
    bool Lethal,
    HitDetection.HitZone HitZone = HitDetection.HitZone.Unknown,
    float ArmorAbsorbed = 0f,
    float ResistanceModifier = 1f,
    bool KnockedDown = false);
