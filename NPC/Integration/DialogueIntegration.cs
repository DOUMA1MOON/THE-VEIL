using System;
using Game.NPC.Interfaces;
namespace Game.NPC.Integration;
public sealed class DialogueIntegration
{
    private readonly INPCDialogueProvider _provider;
    public DialogueIntegration(INPCDialogueProvider provider)=>_provider=provider??throw new ArgumentNullException(nameof(provider));
    public string? GetDialogue(NPCDialogueContext context)=>_provider.IsDialogueAvailable(context)?_provider.GetDialogueId(context):null;
}
