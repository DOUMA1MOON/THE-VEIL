namespace Game.Nexus.Core;
public enum NexusMode { Normal, Humor, Analysis, Protection, Combat, Crisis, ToaPrivate }
public enum NexusState { Uninitialized, Idle, Observing, Processing, Acting, Suspended, Faulted }
public enum NexusProtocolState { Inactive, Active, Suspended, Completed, Failed }
public enum NexusRelationToPlayer { Unknown, Observed, Monitored, Relevant, Threat, Variable, Ally, Neutral, Opposition, CriticalThreat }
public enum NexusTruthMode { FullTruth, PartialTruth, WithheldInformation, Deception, Unknown, Classified }
public enum NexusAccessLevel { Public=0, Corporate=1, Defensive=2, Strategic=3, Secret=4, ToaLevel=5 }
public enum NexusKnowledgeKind { Observation, Fact, Event, Threat, Discovery, Conversation, Decision, SystemState }
public enum NexusActionKind { None, Observe, Communicate, Investigate, Contain, Protect, Route, Command, Escalate, Deescalate }
