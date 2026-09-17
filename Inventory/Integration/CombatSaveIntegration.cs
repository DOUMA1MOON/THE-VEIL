using Game.Inventory.Data;
namespace Game.Inventory.Integration;
public sealed class CombatSaveIntegration
{
    private readonly CombatIntegration _combat;
    public CombatSaveIntegration(CombatIntegration combat)=>_combat=combat??throw new ArgumentNullException(nameof(combat));
    public WeaponStateSaveData CaptureWeapon(string instanceId)=>_combat.TryGetMagazine(instanceId,out var ammo)?new(instanceId,ammo):new(instanceId,0);
    internal bool CanRestoreWeapon(WeaponStateSaveData data)=>_combat.CanRestoreWeaponState(data.InstanceId,data.CurrentMagazineAmmo);
    internal bool CanRestoreActiveWeapon(string? instanceId)=>_combat.CanSetActiveWeapon(instanceId);
    public bool RestoreWeapon(WeaponStateSaveData data)=>_combat.SetMagazine(data.InstanceId,data.CurrentMagazineAmmo);
    public string? CaptureActiveWeapon()=>_combat.GetActiveWeaponInstanceId();
    public bool RestoreActiveWeapon(string? instanceId){ if(string.IsNullOrWhiteSpace(instanceId)){ _combat.ClearActiveWeapon(_combat.OwnerId); return true; } return _combat.SetActiveWeapon(_combat.OwnerId,instanceId); }
    public void ClearRuntimeState()=>_combat.ClearRuntimeState();
}
