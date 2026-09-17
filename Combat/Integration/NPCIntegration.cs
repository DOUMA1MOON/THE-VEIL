using System;
using Game.Combat.Core;
using Game.Combat.Damage;
using Game.Combat.Interfaces;
using Game.NPC.Core;
using Game.Characters.Core;
using Game.NPC.Interfaces;
using Game.World.Core;

namespace Game.Combat.Integration;

public sealed class NPCIntegration : ICombatDamageReceiver, ICombatTarget, ICombatAttackPermissionProvider, ICombatLifecycleReceiver, ICombatWorldEntityProvider, ICombatNpcEntity, ICombatStateProvider, ICombatStateChangeNotifier, ICombatOwnedTargetBinding
{
    private readonly NPCController _npc;
    private readonly INPCCombatProvider _provider;
    private readonly ICombatLethalDamagePolicy? _lethalPolicy;
    public NPCIntegration(NPCController npc, INPCCombatProvider provider, ICombatLethalDamagePolicy? lethalPolicy = null)
    { _npc = npc ?? throw new ArgumentNullException(nameof(npc)); _provider = provider ?? throw new ArgumentNullException(nameof(provider)); _lethalPolicy = lethalPolicy; _npc.StateChanged += OnNpcStateChanged; _npc.Character.StateChanged += OnCharacterStateChanged; _npc.Character.AvailabilityChanged += OnAvailabilityChanged; }
    public event Action<CombatState>? CombatStateChanged;
    private void OnNpcStateChanged(NPCState state) => PublishCurrentState();
    private void OnCharacterStateChanged(CharacterState state) => PublishCurrentState();
    private void OnAvailabilityChanged() => PublishCurrentState();
    private void PublishCurrentState() => CombatStateChanged?.Invoke(GetCurrentCombatState());
    private CombatState GetCurrentCombatState()
    {
        if (!_npc.Character.IsAvailable || _npc.State == NPCState.Unavailable) return CombatState.Disabled;
        if (_npc.Character.State is CharacterState.Dead or CharacterState.Defeated || _npc.State == NPCState.Dead) return CombatState.Dead;
        if (_npc.State == NPCState.Combat) return CombatState.Combat;
        if (_npc.State == NPCState.Fleeing) return CombatState.Fleeing;
        if (_npc.Character.State == CharacterState.Stunned) return CombatState.Stunned;
        if (_npc.Character.State is CharacterState.Injured or CharacterState.Critical || _npc.State == NPCState.Injured) return CombatState.Injured;
        return CombatState.Idle;
    }
    private static CombatState MapState(NPCState state) => state switch { NPCState.Dead => CombatState.Dead, NPCState.Unavailable => CombatState.Disabled, NPCState.Combat => CombatState.Combat, NPCState.Fleeing => CombatState.Fleeing, NPCState.Injured => CombatState.Injured, _ => CombatState.Idle };
    private static CombatState? MapCharacterState(CharacterState state) => state switch { CharacterState.Dead or CharacterState.Defeated => CombatState.Dead, CharacterState.Injured or CharacterState.Critical => CombatState.Injured, CharacterState.Stunned => CombatState.Stunned, _ => null };
    public void Dispose() { _npc.StateChanged -= OnNpcStateChanged; _npc.Character.StateChanged -= OnCharacterStateChanged; _npc.Character.AvailabilityChanged -= OnAvailabilityChanged; }
    public NPCController NPC => _npc;
    public string EntityId => _npc.Data.Identity.NpcId;
    public bool IsAvailable => _npc.Character.IsAvailable && _npc.State is not NPCState.Unavailable;
    public bool IsAlive => _npc.Character.Stats.CurrentHealth > 0f && _npc.Character.State is not CharacterState.Dead and not CharacterState.Defeated && _npc.State is not NPCState.Dead and not NPCState.Unavailable;
    public WorldCoordinate Position => new(_npc.Character.Transform.X, _npc.Character.Transform.Y, _npc.Character.Transform.Z);
    public string RegionId => _npc.Character.WorldPosition.RegionId;
    public string LocationId => _npc.Character.WorldPosition.LocationId;
    public string? PointOfInterestId => _npc.Character.WorldPosition.PointOfInterestId;
    public bool IsSimulationOffline => _npc.SimulationLevel == Game.NPC.AI.NPCSimulationLevel.Offline;
    public bool CanAttack(string attackerId, string targetId) => attackerId == EntityId && IsAvailable && IsAlive && _provider.CanAttack(attackerId, targetId);
    public bool CanReceiveDamage(DamageRequest request) => IsAvailable && IsAlive && _provider.CanReceiveDamage(EntityId);
    public bool ApplyDamage(DamageRequest request, DamageResult result)
    {
        if (!CanReceiveDamage(request)) return false;
        var damage = MathF.Max(0f, result.FinalDamage);
        var lethalAllowed = _lethalPolicy?.AllowLethalDamage(request.SourceId, request.TargetId) ?? result.Lethal;
        if (!lethalAllowed && damage > 0f)
        {
            var health = MathF.Max(0f, _npc.Character.Stats.CurrentHealth);
            if (health <= 0f) return false;
            var epsilon = MathF.Min(0.001f, health * 0.5f);
            damage = MathF.Min(damage, MathF.Max(0f, health - epsilon));
        }
        return damage <= 0f || _npc.ApplyDamage(damage);
    }
    public bool TryGetCombatState(string entityId, out CombatState state)
    {
        if (entityId != EntityId) { state = CombatState.Idle; return false; }
        state = GetCurrentCombatState();
        return true;
    }
    public void OnCombatStarted(string? targetId) => _provider.OnCombatStateChanged(EntityId, true);
    public void OnCombatEnded(string? targetId) => _provider.OnCombatStateChanged(EntityId, false);
    public void EnterCombat(bool value) => _provider.OnCombatStateChanged(EntityId, value);
}
