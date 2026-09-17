namespace Game.Dialogue.Core;

public enum DialogueEndReason { Completed, Interrupted, Cancelled, ConditionFailed, Invalid }
public enum KnowledgeTruthStatus { Unknown, Truth, Lie, PartialTruth, Rumor, Misinterpretation }
public enum KnowledgeType { Fact, Rumor, Secret, Evidence, KnownPerson, KnownLocation, Event, Document }
public enum DialogueParticipantKind { Player, NPC }
public enum DialogueMode { Normal, Cinematic, Subtitle, Ambient }
public enum DialogueTimeScope { Any, Morning, Day, Evening, Night, ExactMinuteRange }