using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Damage;
public enum DamageType { Physical, Fire, Electric, Explosive, Environmental, Special }
public sealed record DamageData(DamageType Type, float BaseAmount);
