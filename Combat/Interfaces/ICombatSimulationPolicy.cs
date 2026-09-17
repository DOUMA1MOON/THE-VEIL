using Game.NPC.AI;
using Game.NPC.Core;

namespace Game.Combat.Interfaces;

/// <summary>Maps the NPC module's authoritative simulation level to Combat processing policy. Combat does not own the level.
/// The ShouldRun* methods are pure mode predicates and never consume scheduler timing; execution must use a timing gate such as CombatSimulationScheduler.Process/TryAcquire*.</summary>
public interface ICombatSimulationPolicy
{
    bool ShouldRunFull(NPCController npc);
    bool ShouldRunPartial(NPCController npc);
    bool ShouldRunSimplified(NPCController npc);
    NPCSimulationLevel GetLevel(NPCController npc);
}
