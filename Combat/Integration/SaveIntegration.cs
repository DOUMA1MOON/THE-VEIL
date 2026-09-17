using System;
using System.Collections.Generic;
using System.Linq;
using Game.Combat.Data;
using Game.Combat.Interfaces;
namespace Game.Combat.Integration;
public sealed class SaveIntegration : ICombatSaveProvider
{
    private readonly Func<string,CombatSaveData> _capture;
    private readonly Action<string,CombatSaveData> _restore;
    public SaveIntegration(Func<string,CombatSaveData> capture, Action<string,CombatSaveData> restore){_capture=capture ?? throw new ArgumentNullException(nameof(capture));_restore=restore ?? throw new ArgumentNullException(nameof(restore));}
    public CombatSaveData Capture(string entityId)=>_capture(entityId);
    public void Restore(string entityId,CombatSaveData data)=>_restore(entityId,data);
}
