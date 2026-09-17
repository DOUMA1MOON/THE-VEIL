using System;
using System.Collections.Generic;
using Game.Characters.Core;
using Game.Characters.Data;
using Game.NPC.Core;
using Game.NPC.Interfaces;
using Game.NPC.Relations;
using Game.NPC.Data;

namespace Game.NPC.Integration;

public sealed class SaveIntegration : INPCSaveProvider
{
    private readonly NPCController _npc;
    private readonly INPCWorldProvider? _world;
    public SaveIntegration(NPCController npc, INPCWorldProvider? world = null)
    {
        _npc = npc ?? throw new ArgumentNullException(nameof(npc));
        _world = world;
    }
    public string NpcId=>_npc.Data.Identity.NpcId;
    public NPCSaveData Capture()
    {
        var c=_npc.Character;var p=c.WorldPosition;var t=c.Transform;
        var character=new CharacterSaveData{CharacterId=c.Definition.CharacterId,X=t.X,Y=t.Y,Z=t.Z,Pitch=t.Pitch,Yaw=t.Yaw,Roll=t.Roll,RegionId=p.RegionId,LocationId=p.LocationId,PointOfInterestId=p.PointOfInterestId,CurrentHealth=c.Stats.CurrentHealth,CurrentStamina=c.Stats.CurrentStamina,State=c.State,IsAvailable=c.IsAvailable,FaceResourceId=c.Visuals.FaceResourceId,HairResourceId=c.Visuals.HairResourceId,EyeResourceId=c.Visuals.EyeResourceId,SkinResourceId=c.Visuals.SkinResourceId,OutfitResourceId=c.Visuals.OutfitResourceId,OutfitSetResourceId=c.Visuals.OutfitSetResourceId,FootwearResourceId=c.Visuals.FootwearResourceId,AccessoriesResourceId=c.Visuals.AccessoriesResourceId,ArmorResourceId=c.Visuals.ArmorResourceId,EquipmentResourceId=c.Visuals.EquipmentResourceId,DamageVariantResourceId=c.Visuals.DamageVariantResourceId};
        var memories=new List<NPCMemorySaveData>();foreach(var m in _npc.Memory.ImportantEvents())memories.Add(new(m.EventId,m.Timestamp,m.Importance,m.Source,m.Result,m.SubjectId,m.Category));
        var s=_npc.Data.Story;
        var schedule=_npc.LastScheduledActivity;
        var scheduleActivity = schedule?.Activity.ToString() ?? _npc.RestoredScheduleActivity;
        var scheduleDestination = schedule?.DestinationId ?? _npc.RestoredScheduleDestinationId;
        var buildingId = ResolveCurrentBuildingId(p.PointOfInterestId) ?? _npc.Data.World.BuildingId;
        var background = s.Background is null ? null : new NPCBackgroundSaveData(s.Background.BackgroundId,s.Background.OriginId,s.Background.OccupationHistoryId,s.Background.StoryRoleId);
        return new(NpcId,character,p.RegionId,p.LocationId,p.PointOfInterestId,buildingId,NPCStateKeys.ToKey(_npc.State),scheduleActivity,scheduleDestination,_npc.PlayerRelationship.Trust,_npc.PlayerRelationship.Respect,_npc.PlayerRelationship.Fear,_npc.PlayerRelationship.Friendship,_npc.PlayerRelationship.Hostility,_npc.PlayerRelationship.Reputation,memories,s.StateId,s.KnowledgeLevel,s.SecretFlags,_npc.Needs.Hunger,_npc.Needs.Thirst,_npc.Needs.Fatigue,_npc.Needs.Safety,_npc.Needs.Social,background);
    }
    public void Restore(NPCSaveData data)
    {
        if(data is null||data.NpcId!=NpcId)throw new ArgumentException("Save data does not belong to this NPC.",nameof(data));
        _npc.Character.SetTransform(new CharacterTransformData(data.Character.X,data.Character.Y,data.Character.Z,data.Character.Pitch,data.Character.Yaw,data.Character.Roll));
        _npc.Character.SetWorldPosition(new CharacterPositionData(data.RegionId,data.LocationId,data.PointOfInterestId, _npc.Character.WorldPosition.Surface));
        _npc.RestoreWorldState(data.RegionId,data.LocationId,data.PointOfInterestId,data.BuildingId,data.Character.X,data.Character.Y,data.Character.Z);
        _npc.Character.SetAvailability(data.Character.IsAvailable);
        _npc.Character.Stats.CurrentHealth=Math.Clamp(data.Character.CurrentHealth,0,_npc.Character.Stats.MaxHealth);
        _npc.Character.Stats.CurrentStamina=Math.Clamp(data.Character.CurrentStamina,0,_npc.Character.Stats.MaxStamina);
        _npc.Character.Visuals.FaceResourceId=data.Character.FaceResourceId;
        _npc.Character.Visuals.HairResourceId=data.Character.HairResourceId;
        _npc.Character.Visuals.EyeResourceId=data.Character.EyeResourceId;
        _npc.Character.Visuals.SkinResourceId=data.Character.SkinResourceId;
        _npc.Character.Visuals.OutfitResourceId=data.Character.OutfitResourceId;
        _npc.Character.Visuals.OutfitSetResourceId=data.Character.OutfitSetResourceId;
        _npc.Character.Visuals.FootwearResourceId=data.Character.FootwearResourceId;
        _npc.Character.Visuals.AccessoriesResourceId=data.Character.AccessoriesResourceId;
        _npc.Character.Visuals.ArmorResourceId=data.Character.ArmorResourceId;
        _npc.Character.Visuals.EquipmentResourceId=data.Character.EquipmentResourceId;
        _npc.Character.Visuals.DamageVariantResourceId=data.Character.DamageVariantResourceId;
        if (!NPCStateKeys.TryParse(data.State, out var npcState))
            throw new ArgumentException($"Unknown NPC state key '{data.State}'.", nameof(data));
        _npc.RestoreState(npcState);
        _npc.RestoreScheduleState(data.ScheduleActivity,data.ScheduleDestinationId);
        _npc.PlayerRelationship.Restore(data.Trust,data.Respect,data.Fear,data.Friendship,data.Hostility,data.Reputation);
        var restored=new List<NPCMemoryEvent>();foreach(var m in data.ImportantMemory)restored.Add(new(m.EventId,m.Timestamp,m.Importance,m.Source,m.Result,m.SubjectId,m.Category));_npc.Memory.Restore(restored);
        _npc.Needs.Restore(data.Hunger,data.Thirst,data.Fatigue,data.Safety,data.Social);
                var background = data.Background is null ? null : new NPCBackground(data.Background.BackgroundId,data.Background.OriginId,data.Background.OccupationHistoryId,data.Background.StoryRoleId);
        _npc.RestoreStory(data.StoryState,data.KnowledgeLevel,data.SecretFlags,background);
    }

    private string? ResolveCurrentBuildingId(string? poiId)
    {
        if (_world is null || string.IsNullOrWhiteSpace(poiId)) return null;
        return _world.TryResolveBuilding(poiId, out var anchor) ? anchor.BuildingId : null;
    }
}
