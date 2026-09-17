using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Core;
public enum CombatState { Idle, PreparingAttack, Attacking, Recovering, Blocking, Dodging, Stunned, KnockedDown, Injured, Dead, Combat, SearchingTarget, Fleeing, Disabled }
