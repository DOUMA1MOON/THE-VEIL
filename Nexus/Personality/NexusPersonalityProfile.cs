namespace Game.Nexus.Personality;
public sealed record NexusPersonalityProfile(
    float Formality=0.95f, float Humor=0.35f, float Sarcasm=0.25f, float Directness=0.85f,
    float Patience=0.9f, float Loyalty=1f, float RiskTolerance=0.25f, float ProtectionPriority=1f)
{
    public NexusPersonalityProfile Validate() => this with {
        Formality=Math.Clamp(Formality,0,1), Humor=Math.Clamp(Humor,0,1),
        Sarcasm=Math.Clamp(Sarcasm,0,1), Directness=Math.Clamp(Directness,0,1),
        Patience=Math.Clamp(Patience,0,1), Loyalty=Math.Clamp(Loyalty,0,1),
        RiskTolerance=Math.Clamp(RiskTolerance,0,1), ProtectionPriority=Math.Clamp(ProtectionPriority,0,1)
    };
}
