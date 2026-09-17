using System;
using System.Collections.Generic;
using System.Linq;
using Game.Combat.Events;
namespace Game.Combat.Integration;
public interface ICombatUiSink { void OnCombatEvent(CombatEvent e); }
public sealed class UIIntegration
{
    private readonly ICombatUiSink? _sink;
    public UIIntegration(ICombatUiSink? sink=null)=>_sink=sink;
    public void Publish(CombatEvent e)=>_sink?.OnCombatEvent(e);
}
