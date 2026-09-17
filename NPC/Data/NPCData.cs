using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Game.Characters.Data;
using Game.NPC.Schedule;

namespace Game.NPC.Data;

public sealed class NPCData
{
    public NPCIdentity Identity { get; }
    public NPCArchetype Archetype { get; }
    public NPCPersonality Personality { get; }
    public NPCAppearance Appearance { get; }
    public NPCStats Stats { get; }
    public NPCWorldState World { get; }
    public NPCSchedule Schedule { get; }
    public NPCStoryState Story { get; }
    public NPCWorldLinks WorldLinks { get; }

    public string StoryState => Story.StateId;
    public int KnowledgeLevel => Story.KnowledgeLevel;

    public NPCData(NPCIdentity identity,NPCArchetype archetype,NPCPersonality personality,NPCAppearance appearance,NPCStats stats,NPCWorldState world,NPCSchedule schedule,
        string storyState="default",int knowledgeLevel=0,IReadOnlySet<string>? secretFlags=null,NPCBackground? background=null,NPCWorldLinks? worldLinks=null)
    {
        Identity=identity??throw new ArgumentNullException(nameof(identity));Archetype=archetype;Personality=personality??throw new ArgumentNullException(nameof(personality));
        Appearance=appearance??throw new ArgumentNullException(nameof(appearance));Stats=stats??throw new ArgumentNullException(nameof(stats));Stats.Validate();World=world??throw new ArgumentNullException(nameof(world));Schedule=schedule??throw new ArgumentNullException(nameof(schedule));
        WorldLinks=worldLinks??NPCWorldLinks.Empty;
        Story=new NPCStoryState(storyState,knowledgeLevel,secretFlags??new HashSet<string>(StringComparer.Ordinal),background);
    }
    public CharacterDefinition ToCharacterDefinition()=>new(Identity.NpcId,Identity.CharacterNameLocalizationKey,Identity.DescriptionLocalizationKey,Identity.Gender,Identity.Age);
}

public sealed class NPCWorldState
{
    public string RegionId{get;private set;} public string LocationId{get;private set;} public string? PointOfInterestId{get;private set;} public string? BuildingId{get;private set;}
    public double X{get;private set;} public double Y{get;private set;} public double Z{get;private set;}
    public NPCWorldState(string regionId,string locationId,string? pointOfInterestId=null,string? buildingId=null,double x=0,double y=0,double z=0){RegionId=Req(regionId,nameof(regionId));LocationId=Req(locationId,nameof(locationId));PointOfInterestId=Opt(pointOfInterestId);BuildingId=Opt(buildingId);ValidateCoordinates(x,y,z);X=x;Y=y;Z=z;}
    public void UpdateRuntimeCoordinates(double x,double y,double z){ValidateCoordinates(x,y,z);X=x;Y=y;Z=z;}
    public void RestoreRuntimeState(string regionId,string locationId,string? pointOfInterestId,string? buildingId,double x,double y,double z)
    {
        RegionId=Req(regionId,nameof(regionId)); LocationId=Req(locationId,nameof(locationId)); PointOfInterestId=Opt(pointOfInterestId); BuildingId=Opt(buildingId); ValidateCoordinates(x,y,z); X=x; Y=y; Z=z;
    }
    private static void ValidateCoordinates(double x,double y,double z)
    {
        if (double.IsNaN(x)||double.IsInfinity(x)||double.IsNaN(y)||double.IsInfinity(y)||double.IsNaN(z)||double.IsInfinity(z))
            throw new ArgumentOutOfRangeException("coordinates");
    }
    private static readonly Regex StableIdPattern = new("^[a-z0-9]+(?:_[a-z0-9]+)*$", RegexOptions.Compiled);
    static string Req(string v,string n){if(string.IsNullOrWhiteSpace(v)||!StableIdPattern.IsMatch(v.Trim()))throw new ArgumentException("Stable IDs must use lowercase letters, numbers, and underscores.",n);return v.Trim();}
    static string? Opt(string? v)=>string.IsNullOrWhiteSpace(v)?null:Req(v,nameof(v));
}
public sealed record NPCBackground
{
    public string BackgroundId { get; init; }
    public string OriginId { get; init; }
    public string OccupationHistoryId { get; init; }
    public string StoryRoleId { get; init; }

    public NPCBackground(string backgroundId, string originId, string occupationHistoryId, string storyRoleId)
    {
        if (string.IsNullOrWhiteSpace(backgroundId) || string.IsNullOrWhiteSpace(originId) ||
            string.IsNullOrWhiteSpace(occupationHistoryId) || string.IsNullOrWhiteSpace(storyRoleId))
            throw new ArgumentException("Background identifiers are required.");
        BackgroundId = backgroundId; OriginId = originId; OccupationHistoryId = occupationHistoryId; StoryRoleId = storyRoleId;
    }

    public void Deconstruct(out string backgroundId, out string originId, out string occupationHistoryId, out string storyRoleId)
    {
        backgroundId = BackgroundId; originId = OriginId; occupationHistoryId = OccupationHistoryId; storyRoleId = StoryRoleId;
    }
}
public sealed class NPCStoryState
{
    public string StateId { get; private set; }
    public int KnowledgeLevel { get; private set; }
    public IReadOnlySet<string> SecretFlags { get; private set; }
    public NPCBackground? Background { get; private set; }
    public NPCStoryState(string stateId="default",int knowledgeLevel=0,IReadOnlySet<string>? secretFlags=null,NPCBackground? background=null)
    { StateId=string.IsNullOrWhiteSpace(stateId)?"default":stateId; KnowledgeLevel=Math.Clamp(knowledgeLevel,0,100); SecretFlags=CopyFlags(secretFlags); Background=background; }
    public void Restore(string stateId,int knowledgeLevel,IReadOnlySet<string>? secretFlags,NPCBackground? background=null)
    { StateId=string.IsNullOrWhiteSpace(stateId)?"default":stateId; KnowledgeLevel=Math.Clamp(knowledgeLevel,0,100); SecretFlags=CopyFlags(secretFlags); Background=background??Background; }
    private static IReadOnlySet<string> CopyFlags(IReadOnlySet<string>? flags) =>
        flags is null
            ? new HashSet<string>(StringComparer.Ordinal)
            : new HashSet<string>(flags, StringComparer.Ordinal);
    public bool Knows(string secretFlag)=>SecretFlags.Contains(secretFlag);
}

public sealed class NPCWorldLinks
{
    public static NPCWorldLinks Empty { get; } = new();
    public string? HomeId { get; init; }
    public string? WorkplaceId { get; init; }
    public IReadOnlyList<string> PublicPlaceIds { get; init; } = [];
    public IReadOnlyList<string> ShopIds { get; init; } = [];
    public IReadOnlyList<string> PreferredRoadIds { get; init; } = [];
    public IReadOnlyList<string> DangerZoneIds { get; init; } = [];
    public IReadOnlyList<string> QuestLocationIds { get; init; } = [];
    public IReadOnlyList<string> RestrictedLocationIds { get; init; } = [];
    public IReadOnlyList<string> FactionTerritoryIds { get; init; } = [];
}
