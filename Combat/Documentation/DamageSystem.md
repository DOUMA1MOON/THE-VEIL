# Damage System

1. Validate the receiver.
2. Evaluate defense and policy inputs.
3. Calculate damage.
4. The Character/NPC adapter applies damage to the authoritative health system.
5. A non-lethal story policy clamps damage strictly above zero health.
6. After application, `DamageSystem` derives `DamageResult.Lethal` from the authoritative receiver state.

Therefore normal Characters/NPCs can die when health reaches zero. A non-lethal policy is the only integration layer that intentionally prevents that death. Combat never owns health.
