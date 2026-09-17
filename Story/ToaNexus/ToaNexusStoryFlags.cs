namespace Game.Story.ToaNexus;

/// <summary>
/// Story flags for gradual discovery of the canonical TOA/Nexus origin.
/// These flags are additive and do not replace the existing StoryFlags.
/// </summary>
public static class ToaNexusStoryFlags
{
    public const string NexusOriginTraceFound = "story.toa_nexus.origin.trace_found";
    public const string NexusV01Discovered = "story.toa_nexus.nexus_v01.discovered";
    public const string NexusIdentityConfirmed = "story.toa_nexus.nexus.identity_confirmed";
    public const string FirstNexusDisagreementKnown = "story.toa_nexus.first_disagreement.known";
    public const string NexusUnderstandingKnown = "story.toa_nexus.emotional_understanding.known";
    public const string NexusRequestKnown = "story.toa_nexus.request.known";
    public const string ToaNexusAbsenceSceneKnown = "story.toa_nexus.absence_scene.known";
    public const string ToaControlOriginKnown = "story.toa_nexus.toa_control_origin.known";
    public const string ToaNexusFriendshipKnown = "story.toa_nexus.friendship.known";
    public const string ToaNexusFullContextKnown = "story.toa_nexus.full_context.known";
}
