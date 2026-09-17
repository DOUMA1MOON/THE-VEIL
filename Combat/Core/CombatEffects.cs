using System;
using System.Collections.Generic;
using System.Linq;
namespace Game.Combat.Core;
public sealed record CombatEffect(string EffectId,float Duration,float Magnitude);
public sealed class CombatEffects { public event Action<string,string>? EffectTriggered; public void Trigger(string entityId,string effectId)=>EffectTriggered?.Invoke(entityId,effectId); }
