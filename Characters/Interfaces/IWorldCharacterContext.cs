using Game.Characters.Core;

namespace Game.Characters.Interfaces
{
    // Characters consumes only this minimal contract. World owns the implementation and remains spatial authority.
    public interface IWorldCharacterContext
    {
        bool TryGetPosition(string characterId, out CharacterPositionData position);
        bool TrySetPosition(string characterId, CharacterTransformData transform, out CharacterPositionData position);
        SurfaceType GetSurfaceAt(CharacterTransformData transform);
        bool IsPositionValid(CharacterTransformData transform);
    }
}
