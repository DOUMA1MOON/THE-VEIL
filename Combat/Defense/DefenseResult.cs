namespace Game.Combat.Defense;

public sealed record DefenseResult(
    float DamageModifier,
    bool Blocked = false,
    bool Dodged = false,
    bool Parried = false,
    bool IsLethal = true,
    float FlatAbsorption = 0f,
    float ResistanceModifier = 1f,
    float KnockdownThreshold = 0f);
