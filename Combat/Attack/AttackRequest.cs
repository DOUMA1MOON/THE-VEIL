using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Attack;
public sealed record AttackRequest(string AttackerId, string? TargetId, AttackData Attack, string? WeaponId = null, long Timestamp = 0);
