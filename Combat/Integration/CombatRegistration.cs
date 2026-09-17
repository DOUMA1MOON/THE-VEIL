using System;
using Game.Combat.Core;
using Game.Combat.Damage;
using Game.Combat.Interfaces;
using Game.NPC.Interfaces;

namespace Game.Combat.Integration;

/// <summary>Convenience registration only; authoritative state remains in Characters/NPC/World.</summary>
public sealed class CombatRegistration
{
    private readonly CombatManager _manager;
    private readonly DamageSystem _damage;
    private readonly WorldIntegration _world;
    private readonly CombatStaminaRegistry _stamina;
    private readonly CombatEntityRegistry _entities;
    private readonly CombatPermissionRegistry _permissions;
    private readonly Weapons.WeaponSystem? _weapons;
    private readonly Weapons.ReloadSystem? _reload;
    private readonly CombatFactionRegistry? _factions;

    public CombatRegistration(CombatManager manager, DamageSystem damage, WorldIntegration world, CombatStaminaRegistry stamina,
        CombatEntityRegistry entities, CombatPermissionRegistry permissions, Weapons.WeaponSystem? weapons = null, Weapons.ReloadSystem? reload = null, CombatFactionRegistry? factions = null)
    {
        _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        _damage = damage ?? throw new ArgumentNullException(nameof(damage));
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _stamina = stamina ?? throw new ArgumentNullException(nameof(stamina));
        _entities = entities ?? throw new ArgumentNullException(nameof(entities));
        _permissions = permissions ?? throw new ArgumentNullException(nameof(permissions));
        _weapons = weapons;
        _reload = reload; _factions = factions;
    }

    public CharacterIntegration RegisterCharacter(Game.Characters.Core.Character character, ICombatLethalDamagePolicy? lethalPolicy = null, ICombatFactionProvider? factionProvider = null)
    {
        if (character is null) throw new ArgumentNullException(nameof(character));
        var entityId = character.Definition.CharacterId;
        EnsureEntityAvailable(entityId);
        var adapter = new CharacterIntegration(character, lethalPolicy);
        var managerRegistered = false; var damageRegistered = false; var worldRegistered = false;
        var entityRegistered = false; var staminaRegistered = false; var permissionRegistered = false; var factionRegistered = false;
        try
        {
            _manager.RegisterTarget(adapter, adapter); managerRegistered = true;
            _damage.Register(adapter.EntityId, adapter); damageRegistered = true;
            _world.RegisterEntity(adapter); worldRegistered = true;
            _entities.Register(adapter, adapter); entityRegistered = true;
            _stamina.Register(adapter, adapter.EntityId); staminaRegistered = true;
            _permissions.Register(adapter.EntityId, adapter); permissionRegistered = true;
            if (_factions is not null && factionProvider is not null) { _factions.Register(adapter.EntityId, factionProvider); factionRegistered = true; }
            return adapter;
        }
        catch
        {
            if (factionRegistered) _factions!.Unregister(entityId);
            if (permissionRegistered) _permissions.Unregister(entityId);
            if (staminaRegistered) _stamina.Unregister(entityId);
            if (entityRegistered) _entities.Unregister(entityId);
            if (worldRegistered) _world.UnregisterEntity(entityId);
            if (damageRegistered) _damage.Unregister(entityId);
            if (managerRegistered) _manager.Unregister(entityId);
            throw;
        }
    }

    public NPCIntegration RegisterNpc(Game.NPC.Core.NPCController npc, INPCCombatProvider combatProvider, ICombatLethalDamagePolicy? lethalPolicy = null, ICombatFactionProvider? factionProvider = null)
    {
        if (npc is null) throw new ArgumentNullException(nameof(npc));
        if (combatProvider is null) throw new ArgumentNullException(nameof(combatProvider));
        var entityId = npc.Data.Identity.NpcId;
        EnsureEntityAvailable(entityId);
        var adapter = new NPCIntegration(npc, combatProvider, lethalPolicy);
        var stamina = new NPCStaminaAdapter(npc);
        var managerRegistered = false; var damageRegistered = false; var worldRegistered = false;
        var entityRegistered = false; var staminaRegistered = false; var permissionRegistered = false; var factionRegistered = false;
        try
        {
            _manager.RegisterTarget(adapter, adapter); managerRegistered = true;
            _damage.Register(adapter.EntityId, adapter); damageRegistered = true;
            _world.RegisterEntity(adapter); worldRegistered = true;
            _entities.Register(adapter, adapter); entityRegistered = true;
            _stamina.Register(stamina, adapter.EntityId); staminaRegistered = true;
            _permissions.Register(adapter.EntityId, adapter); permissionRegistered = true;
            if (_factions is not null && factionProvider is not null) { _factions.Register(adapter.EntityId, factionProvider); factionRegistered = true; }
            return adapter;
        }
        catch
        {
            if (factionRegistered) _factions!.Unregister(entityId);
            if (permissionRegistered) _permissions.Unregister(entityId);
            if (staminaRegistered) _stamina.Unregister(entityId);
            if (entityRegistered) _entities.Unregister(entityId);
            if (worldRegistered) _world.UnregisterEntity(entityId);
            if (damageRegistered) _damage.Unregister(entityId);
            if (managerRegistered) _manager.Unregister(entityId);
            throw;
        }
    }


    private void EnsureEntityAvailable(string entityId)
    {
        if (string.IsNullOrWhiteSpace(entityId)) throw new ArgumentException("Entity ID is required.", nameof(entityId));
        if (_manager.TryGet(entityId, out _) || _entities.TryGet(entityId, out _))
            throw new InvalidOperationException($"Combat entity '{entityId}' is already registered. Call Unregister first, or use an explicit replacement workflow.");
    }

    public bool Unregister(string entityId)
    {
        if (string.IsNullOrWhiteSpace(entityId)) return false;
        _reload?.CancelEntity(entityId);
        _damage.Unregister(entityId);
        _world.UnregisterEntity(entityId);
        _stamina.Unregister(entityId);
        _entities.Unregister(entityId);
        _permissions.Unregister(entityId);
        _factions?.Unregister(entityId);
        _weapons?.UnregisterEntity(entityId);
        return _manager.Unregister(entityId);
    }
}
