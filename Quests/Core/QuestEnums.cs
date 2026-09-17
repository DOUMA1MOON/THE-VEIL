namespace Game.Quests.Core;

public enum QuestType { Main, Side, Hidden, Investigation, Exploration, Combat, Collection, Escort, Delivery, Dialogue, MultiStage }
public enum QuestStateStatus { Locked, Available, Active, Completed, Failed, Abandoned }
public enum ObjectiveType { TalkToNpc, FindNpc, FindItem, ItemLost, DeliverItem, ExploreArea, VisitLocation, DefeatTarget, DefeatGroup, ProtectNpc, EscortNpc, CollectItems, FindEvidence, OpenObject, UseItem, PerformAction, SurviveEvent, ReachLocation, MakeChoice, CompleteQuest, WaitForEvent }
public enum ObjectiveProgressMode { EventCount, Boolean, Quantity }
public enum QuestVisibility { Visible, Hidden }
public enum QuestCompletionPolicy { AllObjectives, AnyObjective }
public enum ComparisonOperator { Equal, NotEqual, Greater, GreaterOrEqual, Less, LessOrEqual }
public enum QuestValueType { String, Integer, Float, Boolean }
