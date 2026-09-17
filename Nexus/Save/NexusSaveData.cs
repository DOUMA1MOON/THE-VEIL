namespace Game.Nexus.Save;
using Game.Nexus.Core;
using Game.Nexus.Knowledge;
using Game.Nexus.Memory;
using Game.Nexus.Personality;
using Game.Nexus.Access;
public sealed record NexusProtocolSaveData(string Id,NexusProtocolState State);
public sealed record NexusSaveData(int Version,NexusStateData State,IReadOnlyList<NexusProtocolSaveData> Protocols,
    IReadOnlyList<NexusKnowledgeRecord> Knowledge,IReadOnlyList<NexusMemoryRecord> Memory,
    IReadOnlyDictionary<string,int> Priorities,IReadOnlyList<NexusAccessRule> AccessRules,NexusPersonalityProfile Personality,
    IReadOnlyDictionary<string,NexusAccessLevel>? AccessLevels=null);
public interface INexusSaveProvider { NexusSaveData Capture(); void Restore(NexusSaveData data); }
public interface INexusSaveSerializer { string Serialize(NexusSaveData data); NexusSaveData Deserialize(string json); }
