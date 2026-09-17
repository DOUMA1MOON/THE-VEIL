using Game.Dialogue.Events;
using Game.Quests.Core;
using Game.Quests.Events;

namespace Game.Dialogue.Integration.Quests;

public sealed class QuestDialogueAdapter : IDisposable
{
    private readonly QuestManager _quests;
    private readonly IDisposable _subscription;
    public QuestDialogueAdapter(QuestManager quests, IDialogueEventSink dialogueEvents)
    {
        _quests = quests ?? throw new ArgumentNullException(nameof(quests));
        _subscription = (dialogueEvents ?? throw new ArgumentNullException(nameof(dialogueEvents))).Subscribe(OnDialogueEvent);
    }
    private void OnDialogueEvent(DialogueEvent e)
    {
        switch (e)
        {
            case DialogueFinishedEvent f when f.Reason == Game.Dialogue.Core.DialogueEndReason.Completed:
                _quests.HandleEvent(new QuestEvent(QuestEventType.NpcDialogueCompleted, f.PrimaryNpcId, ActorId: "player", Value: f.DialogueId));
                break;
            case DialogueChoiceSelectedEvent c:
                _quests.HandleEvent(new QuestEvent(QuestEventType.ChoiceMade, c.ChoiceId, c.NodeId, ActorId: "player", Value: c.DialogueId));
                break;
        }
    }
    public void Dispose() => _subscription.Dispose();
}