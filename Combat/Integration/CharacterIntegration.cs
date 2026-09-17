using System;
using Game.Characters.Core;
using Game.Characters.Interfaces;
using Game.Combat.Damage;
using Game.Combat.Interfaces;
using Game.World.Core;

namespace Game.Combat.Integration;

/// <summary>Adapter over the authoritative Character object. Combat never owns health, stamina, transform or state.</summary>
public sealed class CharacterIntegration : ICombatDamageReceiver, ICombatStaminaProvider, ICombatTarget, ICombatWorldEntityProvider, ICombatStateProvider, ICombatStaminaRefundProvider, ICombatAttackPermissionProvider, ICombatStateChangeNotifier, ICombatOwnedTargetBinding
{
    private readonly Character _character;
    private readonly ICombatLethalDamagePolicy? _lethalPolicy;
    public CharacterIntegration(Character character, ICombatLethalDamagePolicy? lethalPolicy = null)
    { _character = character ?? throw new ArgumentNullException(nameof(character)); _lethalPolicy = lethalPolicy; _character.StateChanged += OnCharacterStateChanged; _character.AvailabilityChanged += OnAvailabilityChanged; }
    public event Action<Core.CombatState>? CombatStateChanged;
    private void OnCharacterStateChanged(CharacterState state) => PublishCurrentState();
    private void OnAvailabilityChanged() => PublishCurrentState();
    private void PublishCurrentState() => CombatStateChanged?.Invoke(GetCurrentCombatState());
    private Core.CombatState GetCurrentCombatState() => !_character.IsAvailable ? Core.CombatState.Disabled : MapState(_character.State);
    private static Core.CombatState MapState(CharacterState state) => state switch { CharacterState.Dead or CharacterState.Defeated => Core.CombatState.Dead, CharacterState.Injured or CharacterState.Critical => Core.CombatState.Injured, CharacterState.Stunned => Core.CombatState.Stunned, _ => Core.CombatState.Idle };
    public void Dispose() { _character.StateChanged -= OnCharacterStateChanged; _character.AvailabilityChanged -= OnAvailabilityChanged; }
    public Character Character => _character;
    public string EntityId => _character.Definition.CharacterId;
    public bool IsAvailable => _character.IsAvailable;
    public bool IsAlive => _character.Stats.CurrentHealth > 0f && _character.State is not CharacterState.Dead and not CharacterState.Defeated;
    public WorldCoordinate Position => new(_character.Transform.X, _character.Transform.Y, _character.Transform.Z);
    public string RegionId => _character.WorldPosition.RegionId;
    public string LocationId => _character.WorldPosition.LocationId;
    public string? PointOfInterestId => _character.WorldPosition.PointOfInterestId;
    public bool CanAttack(string attackerId, string targetId) => attackerId == EntityId && IsAvailable && IsAlive;
    public bool TrySpend(string entityId, float amount) => entityId == EntityId && _character.TrySpendStamina(amount);
    public void Refund(string entityId, float amount) { if (entityId == EntityId && amount > 0f) _character.RestoreStamina(amount); }
    public bool TryGetCombatState(string entityId, out Core.CombatState state)
    {
        if (entityId != EntityId) { state = Core.CombatState.Idle; return false; }
        state = GetCurrentCombatState();
        return true;
    }
    public bool CanReceiveDamage(DamageRequest request) => IsAvailable && IsAlive;
    public bool ApplyDamage(DamageRequest request, DamageResult result)
    {
        if (!CanReceiveDamage(request)) return false;
        var damage = MathF.Max(0f, result.FinalDamage);
        var lethalAllowed = _lethalPolicy?.AllowLethalDamage(request.SourceId, request.TargetId) ?? result.Lethal;
        if (!lethalAllowed && damage > 0f)
        {
            var health = MathF.Max(0f, _character.Stats.CurrentHealth);
            if (health <= 0f) return false;
            var epsilon = MathF.Min(0.001f, health * 0.5f);
            damage = MathF.Min(damage, MathF.Max(0f, health - epsilon));
        }
        if (damage <= 0f) return true;
        return _character.TryApplyHealthChange(-damage);
    }
}
