using Game.Quests.Core;
using Game.Quests.Effects;
using Game.Quests.Events;
using Game.Quests.Repository;
using Game.Quests.Integrations;

namespace Game.Quests.Tests;

public static class QuestSystemTests
{
    public static void RunAll()
    {
        StartsAndCompletesQuest();
        SavesAndRestores();
        ChoiceChangesBranch();
        InventoryObjectiveCompletes();
        NpcDeathFailsProtectQuest();
        DefeatTargetDoesNotSelfFail();
        GlobalStoryStatePersists();
        ChoiceEffectsPersistAndDoNotCrossCompleteUnrelatedQuests();
        EntryConditionBlocksStageTransitionWithoutMutatingStage();
        LocalizationIsIndependentFromLogic();
        ItemRemovedObjectiveCompletes();
        AutomaticStageCycleIsRejected();
        InvalidSaveDoesNotMutateExistingState();
        CompletionEventCanAdvanceDependentQuest();
        ChoiceEventCanAdvanceAnotherQuest();
        CombatCompletedIsForwardedAsEventSurvived();
        QuestValidatesObjectiveChoiceReferences();
    }

    private static QuestManager NewManager(InMemoryQuestRepository repo, IQuestEffectServices? effects = null) =>
        new(repo, effects ?? new DefaultQuestEffectServices());

    private static void StartsAndCompletesQuest()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("q", QuestType.Side, "q.title", "q.desc", new[] { new QuestStage("s", new[] { new QuestObjective("o", ObjectiveType.VisitLocation, "v") }) }));
        var manager = NewManager(repo);
        QuestTestAssert.True(manager.StartQuest("q"), "start");
        manager.HandleEvent(new(QuestEventType.LocationVisited, "v"));
        QuestTestAssert.Equal(QuestStateStatus.Completed, manager.GetStates().Single().Status, "complete");
    }

    private static void SavesAndRestores()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("q", QuestType.Side, "q.title", "q.desc", new[] { new QuestStage("s", new[] { new QuestObjective("o", ObjectiveType.VisitLocation, "v", 2, progressMode: ObjectiveProgressMode.EventCount) }) }));
        var manager = NewManager(repo);
        manager.StartQuest("q"); manager.HandleEvent(new(QuestEventType.LocationVisited, "v"));
        manager.SetGlobalFlag("truth_seen");
        var save = manager.CaptureSave(); var restored = NewManager(repo); restored.RestoreSave(save);
        QuestTestAssert.Equal(1, restored.GetStates().Single().GetCurrentStageState().GetProgress("o"), "progress restored");
        QuestTestAssert.True(restored.HasGlobalFlag("truth_seen"), "global flag restored");
    }

    private static void ChoiceChangesBranch()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("q", QuestType.Side, "q.title", "q.desc", new[] {
            new QuestStage("a", new[] { new QuestObjective("c", ObjectiveType.MakeChoice) }, choices: new[] { new QuestChoice("x", "choice.x", "b") }),
            new QuestStage("b", new[] { new QuestObjective("done", ObjectiveType.PerformAction, "done") })
        }));
        var manager = NewManager(repo); manager.StartQuest("q");
        QuestTestAssert.True(manager.SelectChoice("q", "x"), "choice");
        QuestTestAssert.Equal(1, manager.GetStates().Single().CurrentStageIndex, "branch");
    }

    private static void InventoryObjectiveCompletes()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("q", QuestType.Collection, "q.title", "q.desc", new[] { new QuestStage("s", new[] { new QuestObjective("i", ObjectiveType.CollectItems, "e", 3, progressMode: ObjectiveProgressMode.Quantity) }) }));
        var manager = NewManager(repo); manager.StartQuest("q");
        manager.HandleEvent(new(QuestEventType.ItemAcquired, "e", Quantity: 2)); manager.HandleEvent(new(QuestEventType.ItemAcquired, "e", Quantity: 1));
        QuestTestAssert.Equal(QuestStateStatus.Completed, manager.GetStates().Single().Status, "item completion");
    }

    private static void NpcDeathFailsProtectQuest()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("q", QuestType.Escort, "q.title", "q.desc", new[] { new QuestStage("s", new[] { new QuestObjective("p", ObjectiveType.ProtectNpc, "npc") }) }));
        var manager = NewManager(repo); manager.StartQuest("q"); manager.HandleEvent(new(QuestEventType.CombatTargetDefeated, "npc", Value: "death"));
        QuestTestAssert.Equal(QuestStateStatus.Failed, manager.GetStates().Single().Status, "npc death");
    }

    private static void DefeatTargetDoesNotSelfFail()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("q", QuestType.Combat, "q.title", "q.desc", new[] { new QuestStage("s", new[] { new QuestObjective("kill", ObjectiveType.DefeatTarget, "enemy") }) }));
        var manager = NewManager(repo); manager.StartQuest("q"); manager.HandleEvent(new(QuestEventType.CombatTargetDefeated, "enemy", Value: "death"));
        QuestTestAssert.Equal(QuestStateStatus.Completed, manager.GetStates().Single().Status, "defeat target completes");
    }

    private static void GlobalStoryStatePersists()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("q", QuestType.Main, "q.title", "q.desc", new[] {
            new QuestStage("s", new[] { new QuestObjective("a", ObjectiveType.PerformAction, "a") })
        }));
        var manager = NewManager(repo); manager.SetGlobalFlag("village_truth");
        var save = manager.CaptureSave(); var restored = NewManager(repo); restored.RestoreSave(save);
        QuestTestAssert.True(restored.HasGlobalFlag("village_truth"), "story state");
    }

    private static void ChoiceEffectsPersistAndDoNotCrossCompleteUnrelatedQuests()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("a", QuestType.Side, "a.title", "a.desc", new[] { new QuestStage("s", new[] { new QuestObjective("c", ObjectiveType.MakeChoice) }, choices: new[] { new QuestChoice("pay", "pay", "end", effects: new[] { new SetFlagEffect("paid", global: true) }) }), new QuestStage("end", new[] { new QuestObjective("x", ObjectiveType.PerformAction, "x") }) }));
        repo.Add(new Quest("b", QuestType.Side, "b.title", "b.desc", new[] { new QuestStage("s", new[] { new QuestObjective("c", ObjectiveType.MakeChoice, "other") }, choices: new[] { new QuestChoice("other", "other", "end") }), new QuestStage("end", new[] { new QuestObjective("x", ObjectiveType.PerformAction, "x") }) }));
        var manager = NewManager(repo); manager.StartQuest("a"); manager.StartQuest("b");
        manager.SelectChoice("a", "pay");
        QuestTestAssert.True(manager.HasGlobalFlag("paid"), "choice effect");
        QuestTestAssert.Equal(0, manager.GetStates().Single(x => x.QuestId == "b").CurrentStageIndex, "unrelated choice not triggered");
    }

    private static void EntryConditionBlocksStageTransitionWithoutMutatingStage()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("q", QuestType.Side, "q.title", "q.desc", new[] {
            new QuestStage("a", new[] { new QuestObjective("x", ObjectiveType.PerformAction, "x") }, "b"),
            new QuestStage("b", new[] { new QuestObjective("y", ObjectiveType.PerformAction, "y") }, entryConditions: new[] { new Game.Quests.Conditions.FlagCondition("allowed") })
        }));
        var manager = NewManager(repo); manager.StartQuest("q"); manager.HandleEvent(new(QuestEventType.ActionPerformed, "x"));
        QuestTestAssert.Equal(0, manager.GetStates().Single(x => x.QuestId == "q").CurrentStageIndex, "blocked stage is not entered");
    }

    private static void LocalizationIsIndependentFromLogic()
    {
        var objective = new QuestObjective("o", ObjectiveType.TalkToNpc, "npc", localizationKey: "quest.o");
        QuestTestAssert.Equal("quest.o", objective.LocalizationKey, "key only");
    }
    private static void ItemRemovedObjectiveCompletes()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("q", QuestType.Side, "q.title", "q.desc", new[] { new QuestStage("s", new[] { new QuestObjective("lost", ObjectiveType.ItemLost, "key") }) }));
        var manager = NewManager(repo); manager.StartQuest("q");
        manager.HandleEvent(new(QuestEventType.ItemRemoved, "key"));
        QuestTestAssert.Equal(QuestStateStatus.Completed, manager.GetStates().Single().Status, "item loss completion");
    }

    private static void AutomaticStageCycleIsRejected()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("cycle", QuestType.Side, "q.title", "q.desc", new[] {
            new QuestStage("a", new[] { new QuestObjective("a", ObjectiveType.PerformAction, "a") }, "b"),
            new QuestStage("b", new[] { new QuestObjective("b", ObjectiveType.PerformAction, "b") }, "a")
        }));
        var manager = NewManager(repo); manager.StartQuest("cycle");
        manager.HandleEvent(new(QuestEventType.ActionPerformed, "a"));
        manager.HandleEvent(new(QuestEventType.ActionPerformed, "b"));
        try { manager.HandleEvent(new(QuestEventType.ActionPerformed, "a")); QuestTestAssert.True(false, "cycle should throw"); }
        catch (InvalidOperationException) { }
    }

    private static void InvalidSaveDoesNotMutateExistingState()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("q", QuestType.Side, "q.title", "q.desc", new[] { new QuestStage("s", new[] { new QuestObjective("o", ObjectiveType.PerformAction, "x") }) }));
        var manager = NewManager(repo); manager.StartQuest("q");
        var invalid = manager.CaptureSave() with { Quests = new[] { manager.CaptureSave().Quests[0] with { CurrentStageIndex = 99 } } };
        try { manager.RestoreSave(invalid); QuestTestAssert.True(false, "invalid save should throw"); } catch (InvalidOperationException) { }
        QuestTestAssert.Equal(QuestStateStatus.Active, manager.GetStates().Single().Status, "state preserved after bad save");
    }

    private static void CompletionEventCanAdvanceDependentQuest()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("a", QuestType.Side, "a", "a", new[] { new QuestStage("s", new[] { new QuestObjective("x", ObjectiveType.PerformAction, "x") }) }));
        repo.Add(new Quest("b", QuestType.Side, "b", "b", new[] { new QuestStage("s", new[] { new QuestObjective("done", ObjectiveType.CompleteQuest, "a") }) }));
        var manager = NewManager(repo); manager.StartQuest("a"); manager.StartQuest("b");
        manager.HandleEvent(new(QuestEventType.ActionPerformed, "x"));
        QuestTestAssert.Equal(QuestStateStatus.Completed, manager.GetStates().Single(x => x.QuestId == "b").Status, "dependent completion");
    }

    private static void ChoiceEventCanAdvanceAnotherQuest()
    {
        var repo = new InMemoryQuestRepository();
        repo.Add(new Quest("a", QuestType.Side, "a", "a", new[] {
            new QuestStage("s", new[] { new QuestObjective("c", ObjectiveType.MakeChoice) }, choices: new[] { new QuestChoice("pay", "pay", null) })
        }));
        repo.Add(new Quest("b", QuestType.Side, "b", "b", new[] {
            new QuestStage("s", new[] { new QuestObjective("c", ObjectiveType.MakeChoice, "pay") })
        }));
        var manager = NewManager(repo); manager.StartQuest("a"); manager.StartQuest("b");
        manager.SelectChoice("a", "pay");
        QuestTestAssert.Equal(QuestStateStatus.Completed, manager.GetStates().Single(x => x.QuestId == "b").Status, "choice event propagated");
    }

    private static void QuestValidatesObjectiveChoiceReferences()
    {
        try
        {
            _ = new Quest("bad", QuestType.Side, "bad", "bad", new[] {
                new QuestStage("s", new[] { new QuestObjective("c", ObjectiveType.MakeChoice, "missing") }, choices: new[] { new QuestChoice("real", "real", null) })
            });
            QuestTestAssert.True(false, "invalid choice reference should throw");
        }
        catch (ArgumentException) { }
    }

    private static void CombatCompletedIsForwardedAsEventSurvived()
    {
        QuestEvent? forwarded = null;
        var sink = new QuestCombatSink(e => forwarded = e);
        sink.OnCombatEvent(new Game.Combat.Events.CombatEvent(
            Game.Combat.Events.CombatEventType.CombatCompleted, "combat", EncounterId: "encounter_mind_01", Timestamp: 1700000000000));
        QuestTestAssert.True(forwarded is not null, "combat completion forwarded");
        QuestTestAssert.Equal(QuestEventType.EventSurvived, forwarded!.Type, "combat completion event type");
        QuestTestAssert.Equal("encounter_mind_01", forwarded.TargetId, "combat encounter id preserved");
    }

}