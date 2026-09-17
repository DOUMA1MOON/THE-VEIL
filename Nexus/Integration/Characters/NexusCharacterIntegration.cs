namespace Game.Nexus.Integration.Characters;
using Game.Characters.Core;
public sealed class NexusCharacterIntegration
{
    private readonly Func<string,ICharacter?> _resolve;
    public NexusCharacterIntegration(Func<string,ICharacter?> resolver)=>_resolve=resolver??throw new ArgumentNullException(nameof(resolver));
    public bool Exists(string id)=>_resolve(id)!=null;
    public bool TryGetPosition(string id,out Game.World.Core.WorldCoordinate position)
    {
        position=Game.World.Core.WorldCoordinate.Zero;
        var c=_resolve(id);if(c is null)return false;
        var t=c.Transform;position=new(t.X,t.Y,t.Z);return true;
    }
}
