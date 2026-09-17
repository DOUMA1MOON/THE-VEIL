# Story Module

The Story module contains persistent narrative state that cannot be safely represented only as UI text.

## Final Nexus encounter

- The final opponent is Nexus.
- Nexus does not lose the fight.
- The player can be defeated repeatedly.
- The default intervention threshold is 5 defeats; 4 is also supported.
- TOA appears in the middle of the battle and says the localized equivalent of "Enough."
- Nexus leaves the player's immediate field of view and reappears behind TOA.
- The reveal makes clear that Nexus was not fighting at full power.
- The ending also reveals that the village disaster was not simply caused by TOA: human conflict, greed, betrayal and concealed information contributed to the initial destruction.
- The player leaves the story understanding that the world contains cruelty, injustice, incomplete information and conflicting accounts.

The exact 3D choreography is an engine-level implementation; this module provides the deterministic narrative state and localization contract.

## TOA and Nexus origin history

`Story/Lore/TOA_NEXUS_ORIGIN.md` is the canonical expanded personal history of TOA and Nexus. It adds character motivation and relationship development without introducing new gameplay modules, dependencies, or architecture. The origin is intended to be revealed gradually through the existing Story/Dialogue/Nexus systems.
