namespace Game.Story.ToaNexus;

/// <summary>
/// Ordered narrative milestones for revealing TOA/Nexus history.
/// This is data only; progression is controlled by the existing Story/Quest systems.
/// </summary>
public enum ToaNexusRevealMilestone
{
    OriginTrace,
    NexusV01,
    NexusIdentity,
    FirstDisagreement,
    EmotionalUnderstanding,
    NexusRequest,
    AbsenceScene,
    ToaControlOrigin,
    Friendship,
    FullContext
}

public static class ToaNexusRevealRules
{
    public static bool IsAppropriateForMainChapter(ToaNexusRevealMilestone milestone, int chapter)
    {
        if (chapter < 1 || chapter > 10)
            return false;

        return milestone switch
        {
            ToaNexusRevealMilestone.OriginTrace => chapter >= 1,
            ToaNexusRevealMilestone.NexusV01 => chapter >= 4,
            ToaNexusRevealMilestone.NexusIdentity => chapter >= 5,
            ToaNexusRevealMilestone.FirstDisagreement => chapter >= 6,
            ToaNexusRevealMilestone.EmotionalUnderstanding => chapter >= 7,
            ToaNexusRevealMilestone.NexusRequest => chapter >= 7,
            ToaNexusRevealMilestone.AbsenceScene => chapter >= 8,
            ToaNexusRevealMilestone.ToaControlOrigin => chapter >= 9,
            ToaNexusRevealMilestone.Friendship => chapter >= 9,
            ToaNexusRevealMilestone.FullContext => chapter >= 10,
            _ => false
        };
    }
}
