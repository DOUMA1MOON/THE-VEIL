using System;
using Game.Characters.Core;
using Game.Characters.Data;
using Game.NPC.Data;

namespace Game.NPC.Integration;

public static class CharacterIntegration
{
    public static Character CreateCharacter(NPCData data,CharacterTransformData transform,CharacterPositionData position)
    {
        var stats=new CharacterStats{MaxHealth=data.Stats.MaxHealth,CurrentHealth=data.Stats.MaxHealth,HealthRecoveryPerSecond=data.Stats.HealthRecoveryPerSecond,CriticalHealthThreshold=data.Stats.CriticalHealthThreshold,MaxStamina=data.Stats.MaxStamina,CurrentStamina=data.Stats.MaxStamina,StaminaRecoveryPerSecond=data.Stats.StaminaRecoveryPerSecond,InteractionReach=data.Stats.InteractionReach};
        var visuals=new CharacterVisualData{FaceResourceId=data.Appearance.FaceResourceId,HairResourceId=data.Appearance.HairResourceId,EyeResourceId=data.Appearance.EyeResourceId,SkinResourceId=data.Appearance.SkinResourceId,OutfitSetResourceId=data.Appearance.OutfitSetResourceId,OutfitResourceId=data.Appearance.ClothingResourceId,FootwearResourceId=data.Appearance.FootwearResourceId,AccessoriesResourceId=data.Appearance.AccessoriesResourceId,ArmorResourceId=data.Appearance.ArmorResourceId,EquipmentResourceId=data.Appearance.EquipmentResourceId};
        return new Character(data.ToCharacterDefinition(),transform,position,stats,visuals);
    }
}
