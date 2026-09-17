namespace Game.Nexus.Integration.Dialogue;

using Game.Dialogue.Services;
using Game.Dialogue.Conversation;
using Game.Dialogue.Localization;

public sealed class NexusDialogueIntegration
{
    private readonly DialogueService _dialogue;

    public NexusDialogueIntegration(DialogueService dialogue)
        => _dialogue = dialogue ?? throw new ArgumentNullException(nameof(dialogue));

    // Reuses the production DialogueService; Nexus is represented only by its stable participant id.
    // No second dialogue graph/session system is created here.
    public bool TryStart(
        string dialogueId,
        string participantId,
        DialogueRuntimeContext runtime,
        out DialogueSession? session)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dialogueId);
        ArgumentException.ThrowIfNullOrWhiteSpace(participantId);
        ArgumentNullException.ThrowIfNull(runtime);

        var context = new DialogueRuntimeContext
        {
            PlayerId = runtime.PlayerId,
            PrimaryNpcId = participantId,
            PlayerCharacter = runtime.PlayerCharacter,
            PlayerKnowledge = runtime.PlayerKnowledge,
            NpcResolver = runtime.NpcResolver,
            Inventory = runtime.Inventory,
            Quests = runtime.Quests,
            World = runtime.World,
            Time = runtime.Time,
            Combat = runtime.Combat,
            Reputation = runtime.Reputation,
            WorldRegistry = runtime.WorldRegistry
        };

        return _dialogue.TryStart(dialogueId, context, out session);
    }

    public string Resolve(
        DialogueSession session,
        IDialogueLocalization localization,
        DialogueLanguage language)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(localization);
        return session.ResolveCurrentText(localization, language);
    }
}
