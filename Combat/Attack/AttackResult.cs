using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Attack;
public enum AttackResultStatus { Accepted, Rejected }
public sealed record AttackResult(AttackResultStatus Status, string Reason, Damage.DamageResult? Damage = null, HitDetection.HitResult? Hit = null);
